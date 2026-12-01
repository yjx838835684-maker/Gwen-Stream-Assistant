# Gwen screen assistant - engine. Switches the desktop into a phone-friendly layout
# when a Sunshine stream starts and puts everything back when it ends. ASCII only.
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateSet('Begin', 'End', 'Status', 'Modes', 'StartEngine', 'StopEngine', 'DetectSunshine', 'DetectClient', 'FixIcons', 'Monitor', 'MonitorInputs', 'InitDesktop')]
    [string]$Action,
    [string]$DeviceId,
    [switch]$Force,
    [switch]$Json
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
. (Join-Path $root 'lib\config.ps1')
. (Join-Path $root 'lib\native.ps1')
. (Join-Path $root 'lib\icons.ps1')
. (Join-Path $root 'lib\desktopview.ps1')
. (Join-Path $root 'lib\textscale.ps1')
. (Join-Path $root 'lib\taskbar.ps1')
. (Join-Path $root 'lib\monitor.ps1')
. (Join-Path $root 'lib\bridge.ps1')
Initialize-GwenPaths

function Get-StreamLogPath {
    param($Cfg)
    $p = [string](Get-CfgValue $Cfg 'global.watch.logPath' 'auto')
    if (-not $p -or $p -eq 'auto') { return (Find-SunshineLog) }
    return $p
}

# Try direct -> SYSTEM bridge; returns @{rc; w;h;hz; how}
function Set-ModeAny {
    # -Persist $false: apply the mode only to the live display, do NOT write it into the
    # Windows display registry. Streaming modes must not become the boot default.
    param([string]$Dev, [int]$Width, [int]$Height, [int]$Hz, [bool]$UseBridge = $true, [bool]$Persist = $false)
    $rc = [SSNative]::SetMode($Dev, $Width, $Height, $Hz, $Persist)
    if ($rc -eq 0) { return [ordered]@{ rc = 0; width = $Width; height = $Height; hz = $Hz; how = 'direct' } }
    Write-GwenLog ("mode: direct failed rc={0} for {1}x{2}@{3}" -f $rc, $Width, $Height, $Hz)
    if ($UseBridge) {
        $brc = Invoke-BridgeMode -Width $Width -Height $Height -Hz $Hz -Persist $Persist
        if ($brc -eq 0) {
            Write-GwenLog ("mode: applied via SYSTEM bridge {0}x{1}@{2}" -f $Width, $Height, $Hz)
            return [ordered]@{ rc = 0; width = $Width; height = $Height; hz = $Hz; how = 'bridge' }
        }
        Write-GwenLog ("mode: bridge failed rc={0}" -f $brc)
    }
    return [ordered]@{ rc = $rc; width = $Width; height = $Height; hz = $Hz; how = 'failed' }
}

# ---------------------------------------------------------------------------
# Desktop mode baseline
#
# After a mode change Windows remembers the *current* mode as the boot default.
# If a stream is interrupted (crash / power loss / shutdown while streaming) the
# machine can boot at the phone resolution; later streams then snapshot that as
# "before" and never get the real desktop back. We therefore keep an explicit
# baseline of the user's desktop mode and heal leftovers at startup / before Begin.
# ---------------------------------------------------------------------------

function Parse-ModeString {
    param([string]$Mode)
    if ($Mode -match '^(\d+)x(\d+)@(\d+)') {
        return [ordered]@{ w = [int]$Matches[1]; h = [int]$Matches[2]; hz = [int]$Matches[3] }
    }
    return $null
}

function Get-ConfiguredHostModes {
    param($Cfg)
    $list = @()
    try {
        foreach ($d in @($Cfg.devices)) {
            if ($null -eq $d) { continue }
            $w = [int]$d.hostWidth; $h = [int]$d.hostHeight; $hz = [int]$d.refreshHz
            if ($w -gt 0 -and $h -gt 0 -and $hz -gt 0) { $list += ('{0}x{1}@{2}' -f $w, $h, $hz) }
        }
    } catch { }
    return $list
}

function Test-ModeMatchesAny {
    # Compare "WxH@Hz/Mas" style strings numerically (they carry different suffixes).
    param([string]$Mode, [string[]]$ModeList)
    $pm = Parse-ModeString $Mode
    if ($null -eq $pm) { return $false }
    foreach ($candidate in $ModeList) {
        $pc = Parse-ModeString $candidate
        if ($null -eq $pc) { continue }
        if ($pc.w -eq $pm.w -and $pc.h -eq $pm.h -and $pc.hz -eq $pm.hz) { return $true }
    }
    return $false
}

function Find-LargestDisplayMode {
    # Largest pixel mode (max refresh at that size) - used as a rescue baseline when the
    # desktop is stuck on a phone resolution and no trustworthy snapshot exists yet.
    param([string]$Dev)
    $best = $null
    try {
        foreach ($m in @([SSNative]::Modes($Dev))) {
            $pm = Parse-ModeString $m
            if ($null -eq $pm) { continue }
            if ($null -eq $best) { $best = $pm; continue }
            $pixels = [int64]$pm.w * $pm.h
            $bestPixels = [int64]$best.w * $best.h
            if ($pixels -gt $bestPixels -or ($pixels -eq $bestPixels -and $pm.hz -gt $best.hz)) { $best = $pm }
        }
    } catch { }
    if ($null -eq $best) { return $null }
    return ('{0}x{1}@{2}' -f $best.w, $best.h, $best.hz)
}

function Find-SnapshotForMode {
    # Newest snapshot whose recorded "modeBefore" matches the given mode (used to restore icons).
    param([string]$Mode, [string[]]$ExcludeModes)
    try {
        if (-not $Mode) { return '' }
        $dirs = @(Get-ChildItem -Path $script:SnapDir -Directory -ErrorAction SilentlyContinue | Sort-Object Name -Descending)
        foreach ($d in $dirs) {
            $metaFile = Join-Path $d.FullName 'meta.json'
            if (-not (Test-Path $metaFile)) { continue }
            try { $meta = Get-Content -Path $metaFile -Raw -Encoding UTF8 | ConvertFrom-Json } catch { continue }
            if ($null -eq $meta) { continue }
            $before = [string]$meta.modeBefore
            if (-not $before) { continue }
            if ($ExcludeModes -and (Test-ModeMatchesAny -Mode $before -ModeList $ExcludeModes)) { continue }
            $pm = Parse-ModeString $before
            $target = Parse-ModeString $Mode
            if ($null -eq $pm -or $null -eq $target) { continue }
            if ($pm.w -eq $target.w -and $pm.h -eq $target.h -and $pm.hz -eq $target.hz) { return $d.Name }
        }
    } catch { }
    return ''
}

function Read-DesktopBaselineInfo {
    try {
        $p = $script:BaselinePath
        if (-not (Test-Path $p)) { return $null }
        $node = Get-Content -Path $p -Raw -Encoding UTF8 | ConvertFrom-Json
        if ($null -eq $node) { return $null }
        $mode = [string]$node.mode
        if (-not $mode) { return $null }
        return [ordered]@{ mode = $mode; at = [string]$node.at; snapshotId = [string]$node.snapshotId }
    } catch {
        return $null
    }
}

function Write-DesktopBaseline {
    param([string]$Mode, [string]$SnapshotId = '')
    try {
        $obj = [ordered]@{
            mode       = $Mode
            snapshotId = $SnapshotId
            at         = (Get-Date).ToString('o')
        }
        $obj | ConvertTo-Json -Depth 4 | Set-Content -Path $script:BaselinePath -Encoding UTF8
        return $true
    } catch {
        Write-GwenLog ('write desktop baseline failed: ' + $_.Exception.Message)
        return $false
    }
}

function Find-BaselineFromSnapshots {
    # Look at recent snapshots and take the newest "modeBefore" that is NOT one of the
    # configured phone-resolution targets (those are stream modes, not the desktop).
    param($Cfg)
    try {
        $hostModes = Get-ConfiguredHostModes -Cfg $Cfg
        $dirs = @(Get-ChildItem -Path $script:SnapDir -Directory -ErrorAction SilentlyContinue | Sort-Object Name -Descending)
        foreach ($d in $dirs) {
            $metaFile = Join-Path $d.FullName 'meta.json'
            if (-not (Test-Path $metaFile)) { continue }
            try { $meta = Get-Content -Path $metaFile -Raw -Encoding UTF8 | ConvertFrom-Json } catch { continue }
            if ($null -eq $meta) { continue }
            $before = [string]$meta.modeBefore
            if (-not $before -or $before -eq 'ERR') { continue }
            if (Test-ModeMatchesAny -Mode $before -ModeList $hostModes) { continue }
            if ($null -eq (Parse-ModeString $before)) { continue }
            return [ordered]@{ mode = $before; snapshotId = $d.Name; dir = $d.FullName }
        }
    } catch { }
    return $null
}

function Ensure-DesktopBaseline {
    param($Cfg, $Dev)
    $info = Read-DesktopBaselineInfo
    if ($null -ne $info) { return $info }
    $found = Find-BaselineFromSnapshots -Cfg $Cfg
    if ($null -ne $found) {
        $null = Write-DesktopBaseline -Mode $found.mode -SnapshotId $found.snapshotId
        Write-GwenLog ('desktop baseline seeded from snapshot {0}: {1}' -f $found.snapshotId, $found.mode)
        return [ordered]@{ mode = $found.mode; at = ''; snapshotId = $found.snapshotId }
    }
    $cur = [SSNative]::Current($Dev)
    $hostModes = Get-ConfiguredHostModes -Cfg $Cfg
    if ($cur -ne 'ERR' -and (Test-ModeMatchesAny -Mode $cur -ModeList $hostModes)) {
        # Desktop is sitting on a phone resolution and we have no snapshot to trust:
        # fall back to the largest mode the display supports (normal desktop resolution).
        $rescued = Find-LargestDisplayMode -Dev $Dev
        if ($rescued) {
            $null = Write-DesktopBaseline -Mode $rescued
            Write-GwenLog ('desktop baseline seeded from largest display mode: {0} (current was {1})' -f $rescued, $cur)
            return [ordered]@{ mode = $rescued; at = ''; snapshotId = '' }
        }
    }
    if ($cur -ne 'ERR') {
        $null = Write-DesktopBaseline -Mode $cur
        Write-GwenLog ('desktop baseline seeded from current mode: {0}' -f $cur)
    }
    return [ordered]@{ mode = $cur; at = ''; snapshotId = '' }
}

function Read-LastStreamMode {
    try {
        $p = $script:LastStreamModePath
        if (-not (Test-Path $p)) { return $null }
        $node = Get-Content -Path $p -Raw -Encoding UTF8 | ConvertFrom-Json
        if ($null -eq $node) { return $null }
        if (-not [string]$node.mode) { return $null }
        return [ordered]@{ mode = [string]$node.mode; at = [string]$node.at }
    } catch {
        return $null
    }
}

function Write-LastStreamMode {
    param([string]$Mode)
    try {
        $obj = [ordered]@{ mode = $Mode; at = (Get-Date).ToString('o') }
        $obj | ConvertTo-Json -Depth 4 | Set-Content -Path $script:LastStreamModePath -Encoding UTF8
    } catch { }
}

function Remove-LastStreamMode {
    try { Remove-Item -Path $script:LastStreamModePath -Force -ErrorAction SilentlyContinue } catch { }
}

function Restore-LeftoverStreamMode {
    # Returns $true when a leftover streaming mode was switched back to the desktop baseline.
    # Also returns the baseline snapshot id (via $script:LastBaselineSnapshotId) so the caller
    # can restore the matching icon layout.
    param($Cfg, $Dev)
    $script:LastBaselineSnapshotId = ''
    if (Test-Path $script:InflightPath) { return $false }
    $cur = [SSNative]::Current($Dev)
    if ($cur -eq 'ERR') { return $false }
    $info = Ensure-DesktopBaseline -Cfg $Cfg -Dev $Dev
    $baseline = [string]$info.mode
    if (-not $baseline -or $baseline -eq $cur) { return $false }
    $hostModes = Get-ConfiguredHostModes -Cfg $Cfg
    $lastTarget = Read-LastStreamMode
    $looksLeftover = $false
    if ($null -ne $lastTarget -and $lastTarget.mode -eq $cur) { $looksLeftover = $true }
    if (Test-ModeMatchesAny -Mode $cur -ModeList $hostModes) { $looksLeftover = $true }
    if (-not $looksLeftover) { return $false }
    $parsed = Parse-ModeString $baseline
    if ($null -eq $parsed) { return $false }
    $rc = [SSNative]::SetMode($Dev, $parsed.w, $parsed.h, $parsed.hz, $true)
    if ($rc -ne 0) {
        $brc = Invoke-BridgeMode -Width $parsed.w -Height $parsed.h -Hz $parsed.hz -Persist $true
        if ($brc -eq 0) { $rc = 0 }
    }
    if ($rc -ne 0) {
        Write-GwenLog ('desktop baseline restore failed rc={0} target={1} current={2}' -f $rc, $baseline, $cur)
        return $false
    }
    Start-Sleep -Milliseconds 500
    $now = [SSNative]::Current($Dev)
    Write-GwenLog ('desktop baseline restored: {0} -> {1}' -f $cur, $now)
    Remove-LastStreamMode
    $script:LastBaselineSnapshotId = [string]$info.snapshotId
    if (-not $script:LastBaselineSnapshotId) {
        $script:LastBaselineSnapshotId = Find-SnapshotForMode -Mode $baseline -ExcludeModes (Get-ConfiguredHostModes -Cfg $Cfg)
    }
    return $true
}

function Get-LeftoverBaselineMode {
    # Detection only - never changes the display mode. If the desktop is sitting on a
    # leftover phone resolution (crash / boot), return the known desktop baseline so the
    # stream can snapshot it as "modeBefore" and End can restore it. No pre-stream switch.
    param($Cfg, $Dev)
    if (Test-Path $script:InflightPath) { return '' }
    $cur = [SSNative]::Current($Dev)
    if ($cur -eq 'ERR') { return '' }
    $info = Ensure-DesktopBaseline -Cfg $Cfg -Dev $Dev
    $baseline = [string]$info.mode
    if (-not $baseline -or $baseline -eq $cur) { return '' }
    $hostModes = Get-ConfiguredHostModes -Cfg $Cfg
    $lastTarget = Read-LastStreamMode
    $isLeftover = $false
    if ($null -ne $lastTarget -and $lastTarget.mode -eq $cur) { $isLeftover = $true }
    if (Test-ModeMatchesAny -Mode $cur -ModeList $hostModes) { $isLeftover = $true }
    if (-not $isLeftover) { return '' }
    return $baseline
}

function Start-ScreenOffForStream {
    # Blank the physical screen by switching the monitor to an unused input (DDC/CI).
    # Windows keeps rendering to the real output, so Sunshine capture and the phone stream
    # are NOT affected (DPMS off would break the capture - verified on the real machine).
    # A detached keeper keeps the monitor on the blank input and restores it afterwards.
    $cfg = Get-GwenConfig
    $preferred = [int](Get-CfgValue $cfg 'global.engine.monitorBlankInput' 0)
    $blank = Invoke-MonitorBlank -Preferred $preferred
    if (-not $blank.ok) {
        Write-GwenLog ('BEGIN monitor blank skipped: ' + $blank.reason)
        return 0
    }
    $keeperPid = Start-MonitorOffKeeper
    if ($keeperPid -gt 0) {
        Write-GwenLog ('BEGIN monitor blanked (input 0x{0:x} -> 0x{1:x}, streaming continues), keeper pid={2}' -f $blank.original, $blank.target, $keeperPid)
    } else {
        Write-GwenLog ('BEGIN monitor blanked (input 0x{0:x} -> 0x{1:x}) but keeper failed to start' -f $blank.original, $blank.target)
    }
    return $keeperPid
}

function Stop-ScreenOffForStream {
    # Always stop the keeper first (its exit path restores the monitor input), then run the
    # restore again as a second safety net. End must never leave the physical screen blank.
    param([bool]$Wake = $true)
    $hadKeeper = (Get-MonitorOffKeeperPid) -gt 0
    $hadState = (Test-Path (Join-Path $script:StateDir 'monitor-off.json'))
    Stop-MonitorOffKeeper
    if ($Wake -or $hadKeeper -or $hadState) {
        $restored = Invoke-DisplayWake
        if ($restored) {
            Write-GwenLog 'END monitor restored to the PC input'
        } else {
            Write-GwenLog 'END monitor restore not confirmed (check monitor input switch)'
        }
    }
}

function Invoke-Begin {
    param([string]$DeviceId, [switch]$Force)

    if ((Test-Path $script:InflightPath) -and -not $Force) {
        Write-GwenLog 'BEGIN skipped: already in stream layout'
        return 0
    }

    $t0 = Get-Date
    # a re-verify queued by an earlier session is meaningless now
    Remove-Item -Path $script:PendingIcons -Force -ErrorAction SilentlyContinue
    $cfg = Get-GwenConfig
    $client = Get-ClientInfo
    $clientIp = ''
    if ($client -and $client.ip) { $clientIp = [string]$client.ip }
    $device = Select-Device -Config $cfg -ClientIp $clientIp -DeviceId $DeviceId
    if ($null -eq $device) {
        Write-GwenLog 'BEGIN failed: no device configured'
        Set-LastEvent '串流开始，但还没有配置设备（请在「设备」里添加）'
        return 3
    }

    $dev = [SSNative]::PrimaryDevice()
    $modeBefore = [SSNative]::Current($dev)
    if ($modeBefore -eq 'ERR') { Write-GwenLog 'BEGIN failed: cannot read mode'; return 3 }

    $liveModeAtSnapshot = $modeBefore

    # Never switch the desktop mode outside streaming. If a previous stream died without End
    # (crash / boot), the desktop may still sit on a phone resolution: remember the real
    # baseline as "modeBefore" so End restores it; the stream itself will set the mode anyway.
    try {
        $leftoverBaseline = Get-LeftoverBaselineMode -Cfg $cfg -Dev $dev
        if ($leftoverBaseline) {
            Write-GwenLog ('BEGIN desktop is on leftover mode {0}; End will restore baseline {1}' -f $modeBefore, $leftoverBaseline)
            $modeBefore = $leftoverBaseline
        }
    } catch {
        Write-GwenLog ('BEGIN baseline check failed: ' + $_.Exception.Message)
    }

    # 概览页可以关闭「自适应分辨率」：关闭后串流只记录状态，完全不改分辨率/字号/任务栏/图标。
    $autoResolution = [bool](Get-CfgValue $cfg 'global.engine.autoResolution' $true)
    # 「串流时关闭电脑显示器」：与分辨率自适应无关，始终生效；关屏不影响 Sunshine 采集。
    $monitorOff = [bool](Get-CfgValue $cfg 'global.engine.monitorOff' $false)
    if (-not $autoResolution) {
        $id = Get-Date -Format 'yyyyMMdd-HHmmss'
        $sd = Join-Path $script:SnapDir $id
        New-Item -ItemType Directory -Force -Path $sd | Out-Null
        $targetMode = Get-DisplayMode -Device $device
        $meta = [ordered]@{
            id             = $id
            startedAt      = (Get-Date).ToString('o')
            device         = [string]$device.name
            deviceId       = [string]$device.id
            clientIp       = $clientIp
            modeBefore     = $modeBefore
            autoResolution = $false
            monitorOff     = $monitorOff
            target         = $targetMode
        }
        $meta | ConvertTo-Json -Depth 6 | Set-Content -Path $script:InflightPath -Encoding UTF8
        $meta | ConvertTo-Json -Depth 6 | Set-Content -Path (Join-Path $sd 'meta.json') -Encoding UTF8
        if ($monitorOff) {
            $null = Start-ScreenOffForStream
        }
        Write-GwenLog ("BEGIN target '{0}': auto resolution OFF, keeping current mode {1}" -f $device.name, $modeBefore)
        Set-LastEvent ("串流开始：{0}（保持电脑分辨率 {1}）" -f $device.name, $modeBefore)
        return 0
    }

    $bytes = [SSNative]::Snapshot($dev)
    if ($null -eq $bytes) { Write-GwenLog 'BEGIN failed: display snapshot null'; return 3 }

    $id = Get-Date -Format 'yyyyMMdd-HHmmss'
    $sd = Join-Path $script:SnapDir $id
    New-Item -ItemType Directory -Force -Path $sd | Out-Null
    [System.IO.File]::WriteAllBytes((Join-Path $sd 'display.bin'), $bytes)

    $iconPos = Save-IconPositions -Dest $sd
    $ts = Get-TextScale
    $tb = Get-TaskbarState
    $target = Get-DisplayMode -Device $device

    $meta = [ordered]@{
        id             = $id
        startedAt      = (Get-Date).ToString('o')
        device         = [string]$device.name
        deviceId       = [string]$device.id
        clientIp       = $clientIp
        modeBefore     = $modeBefore
        textScale      = $ts
        taskbar        = $tb
        target         = $target
        applied        = $null
        textScaleWant  = [int](Get-CfgValue $device 'textScalePercent' 100)
        showTaskbar    = [bool](Get-CfgValue $device 'showTaskbar' $true)
        monitorOff     = $monitorOff
        restoreIcons   = [bool](Get-CfgValue $device 'restoreIcons' $true)
        snapshotMode   = $liveModeAtSnapshot
        desktop        = (Get-DesktopViewFlags)
        iconCount      = $(if ($iconPos) { $iconPos.Count } else { 0 })
    }
    $meta | ConvertTo-Json -Depth 8 | Set-Content -Path (Join-Path $sd 'meta.json') -Encoding UTF8
    $meta | ConvertTo-Json -Depth 8 | Set-Content -Path $script:InflightPath -Encoding UTF8

    Get-ChildItem -Path $script:SnapDir -Directory -ErrorAction SilentlyContinue |
        Sort-Object Name -Descending | Select-Object -Skip 20 |
        ForEach-Object { Remove-Item -Path $_.FullName -Recurse -Force -ErrorAction SilentlyContinue }

    Write-GwenLog ("BEGIN target '{0}': {1}x{2}@{3}  from {4}  icons={5} textScale={6}" -f $device.name, $target.width, $target.height, $target.hz, $modeBefore, $meta.iconCount, $ts.value)

    $bridgeOn = [bool](Get-CfgValue $cfg 'global.engine.bridgeEnabled' $true)
    $allowFallback = [bool](Get-CfgValue $cfg 'global.engine.fallbackToClosestMode' $true)

    $applied = Set-ModeAny -Dev $dev -Width $target.width -Height $target.height -Hz $target.hz -UseBridge $bridgeOn -Persist $false
    if ($applied.rc -ne 0 -and $allowFallback) {
        $alt = Find-ClosestMode -Dev $dev -Width $target.width -Height $target.height -Hz $target.hz
        if ($alt) {
            Write-GwenLog ("BEGIN target mode unavailable, falling back to {0}x{1}@{2}" -f $alt.width, $alt.height, $alt.hz)
            $applied = Set-ModeAny -Dev $dev -Width $alt.width -Height $alt.height -Hz $alt.hz -UseBridge $bridgeOn -Persist $false
        }
    }
    Start-Sleep -Milliseconds 400
    if ($applied.rc -ne 0) {
        Write-GwenLog ("BEGIN failed: SetMode rc={0}; rolling back" -f $applied.rc)
        [SSNative]::ApplyBytes($dev, $bytes, $true) | Out-Null
        Remove-Item -Path $script:InflightPath -Force -ErrorAction SilentlyContinue
        Set-LastEvent ("串流开始失败：{0}x{1}@{2} 不可用" -f $target.width, $target.height, $target.hz)
        return 2
    }
    $meta.applied = $applied
    $meta | ConvertTo-Json -Depth 8 | Set-Content -Path $script:InflightPath -Encoding UTF8
    # remember what we applied: if this process dies, the next start can recognise the leftover mode
    Write-LastStreamMode -Mode ([SSNative]::Current($dev))

    # Only touch explorer when the text scale really changes: every restart is a
    # chance for the shell to re-flow the desktop icons.
    $scaleChanged = $false
    if ($meta.textScaleWant -gt 100 -and [int]$ts.value -ne [int]$meta.textScaleWant) {
        Set-TextScale -Percent $meta.textScaleWant
        $scaleChanged = $true
        Stop-Explorer
        Start-Explorer
        Write-GwenLog ("BEGIN text scale {0} -> {1} (explorer restarted)" -f $ts.value, $meta.textScaleWant)
    }

    # 「串流时开启任务栏」：开 = 任务栏始终显示（关掉自动隐藏）；关 = 串流时自动隐藏任务栏。
    # 无论原来的自动隐藏状态是什么，都按这个开关强制设定，结束时 Restore-TaskbarState 还原。
    if ($null -ne $tb) {
        $wantAutoHide = -not $meta.showTaskbar
        $null = Set-TaskbarAutoHide -Enabled $wantAutoHide
        if ([SSAppbar]::IsAutoHide() -eq $wantAutoHide) {
            if ($wantAutoHide) { Write-GwenLog 'BEGIN taskbar auto-hide enabled (stream: taskbar hidden)' }
            else { Write-GwenLog 'BEGIN taskbar auto-hide disabled (stream: taskbar shown)' }
        } else {
            Write-GwenLog ("BEGIN taskbar auto-hide could not be set to {0}" -f $wantAutoHide)
        }
    }

    # 分辨率变了以后 shell 会按新桌面重新排图标。这里按“图标格子”重新做一套自适应排布：
    # 保持原来从左到右的阅读顺序，按当前真实图标间距摆列，细长屏自动减少每列行数，
    # 最下面一行不会越界（不够放就整体上移/换到下一列）。END 时仍恢复原始像素位置。
    if ($meta.restoreIcons -and $iconPos -and $iconPos.Count -gt 0 -and $modeBefore -match '^(\d+)x(\d+)') {
        $oldW = [int]$matches[1]
        $oldH = [int]$matches[2]
        $nowMode = [SSNative]::Current($dev)
        if ($nowMode -match '^(\d+)x(\d+)') {
            $newW = [int]$matches[1]
            $newH = [int]$matches[2]
            if ($oldW -ne $newW -or $oldH -ne $newH) {
                try {
                    # 先把桌面视图状态（FFlags/ListView 样式）写回，避免 shell 开启“自动排列”持续重排
                    $null = Restore-DesktopViewFlags -State $meta.desktop
                    $cell = Get-IconCellSize
                    $scaled = Adapt-IconPositions -Positions $iconPos -FromWidth $oldW -FromHeight $oldH -ToWidth $newW -ToHeight $newH -CellWidth $cell.width -CellHeight $cell.height
                    $mapped = 0
                    for ($i = 0; $i -lt 8; $i++) {
                        Start-Sleep -Milliseconds 350
                        $mapped = [SSIcons]::Apply($scaled)
                        $probe = $null
                        try { $probe = [SSIcons]::Snapshot() } catch { }
                        if ($null -ne $probe) {
                            $mf = Get-IconMismatch -Current $probe -Want $scaled
                            if ($mf.bad.Count -le 1) { break }
                        }
                    }
                    # shell 有时会在 1~2 秒后再重排一次，补一次
                    Start-Sleep -Milliseconds 1200
                    $late = $null
                    try { $late = [SSIcons]::Snapshot() } catch { }
                    if ($null -ne $late) {
                        $mf2 = Get-IconMismatch -Current $late -Want $scaled
                        if ($mf2.bad.Count -gt 2) {
                            $mapped += [SSIcons]::Apply($scaled)
                            Start-Sleep -Milliseconds 300
                        }
                    }
                    $layoutUnchanged = ($scaled.Count -eq $iconPos.Count)
                    if ($layoutUnchanged) {
                        for ($k = 0; $k -lt $scaled.Count; $k++) {
                            if ($scaled[$k] -ne $iconPos[$k]) { $layoutUnchanged = $false; break }
                        }
                    }
                    if ($layoutUnchanged) {
                        Write-GwenLog ("BEGIN icons fit new desktop {0}x{1} -> {2}x{3}: original layout kept untouched" -f $oldW, $oldH, $newW, $newH)
                    } else {
                        Write-GwenLog ("BEGIN icons re-laid out (top-left) {0}x{1} -> {2}x{3} cell={4}x{5}: moved={6}" -f $oldW, $oldH, $newW, $newH, $cell.width, $cell.height, $mapped)
                    }
                } catch {
                    Write-GwenLog ("BEGIN icon adapt failed: " + $_.Exception.Message)
                }
            }
        }
    }


    # 最后关显示器（可选）：用 DPMS 关屏，桌面仍在合成、采集不中断；结束时再点亮。
    if ($meta.monitorOff) {
        $null = Start-ScreenOffForStream
    }

    Write-GwenLog ("BEGIN done in {0:N1}s: now={1} ({2}) textScale={3} taskbarAutoHide={4}" -f ((Get-Date) - $t0).TotalSeconds, [SSNative]::Current($dev), $applied.how, (Get-TextScale).value, [SSAppbar]::IsAutoHide())
    Set-LastEvent ("串流开始：{0} → {1}x{2}@{3}" -f $device.name, $applied.width, $applied.height, $applied.hz)
    return 0
}

function Invoke-End {
    if (-not (Test-Path $script:InflightPath)) { Write-GwenLog 'END skipped: no inflight state'; return 0 }

    $t0 = Get-Date
    $meta = Get-Content -Path $script:InflightPath -Raw -Encoding UTF8 | ConvertFrom-Json
    $sd = Join-Path $script:SnapDir $meta.id
    $monitorStateFile = Join-Path $script:StateDir 'monitor-off.json'
    $needMonitorRestore = $meta.monitorOff -or (Test-Path $monitorStateFile) -or ((Get-MonitorOffKeeperPid) -gt 0)
    if ($meta.autoResolution -eq $false) {
        if ($needMonitorRestore) {
            Stop-ScreenOffForStream
        }
        Remove-Item -Path $script:InflightPath -Force -ErrorAction SilentlyContinue
        Set-LastEvent '串流结束（保持电脑分辨率，无需还原）'
        Write-GwenLog 'END (auto resolution OFF): nothing to restore'
        return 0
    }
    if ($needMonitorRestore) {
        Stop-ScreenOffForStream
    }
    $dev = [SSNative]::PrimaryDevice()
    $binPath = Join-Path $sd 'display.bin'
    if (-not (Test-Path $binPath)) { Write-GwenLog 'END failed: snapshot missing'; return 3 }

    $cfg = Get-GwenConfig
    $bridgeOn = [bool](Get-CfgValue $cfg 'global.engine.bridgeEnabled' $true)

    # Put the desktop view flags back BEFORE the mode change so the shell does not
    # re-flow icons under a different "auto arrange / align to grid" state.
    $flagsFirst = $null
    try { $flagsFirst = Restore-DesktopViewFlags -State $meta.desktop } catch { }
    if ($null -ne $flagsFirst -and ($flagsFirst.fflagsChanged -or $flagsFirst.styleChanged)) {
        Write-GwenLog ("END desktop view flags restored (fflags={0}, style={1})" -f $flagsFirst.fflagsChanged, $flagsFirst.styleChanged)
    }

    $bytes = [System.IO.File]::ReadAllBytes($binPath)
    $rc = [SSNative]::ApplyBytes($dev, $bytes, $true)
    if ($rc -ne 0 -and $meta.modeBefore -match '^(\d+)x(\d+)@(\d+)') {
        if ($bridgeOn) {
            $brc = Invoke-BridgeMode -Width ([int]$Matches[1]) -Height ([int]$Matches[2]) -Hz ([int]$Matches[3]) -Persist $true
            if ($brc -eq 0) {
                Write-GwenLog ("END restore via SYSTEM bridge (ApplyBytes was rc={0})" -f $rc)
                $rc = 0
            } else {
                Write-GwenLog ("END bridge fallback failed rc={0}" -f $brc)
            }
        }
    }
    Start-Sleep -Milliseconds 500
    Write-GwenLog ("END restore display rc={0} now={1}" -f $rc, [SSNative]::Current($dev))

    # If the snapshot was taken while the desktop was already on a leftover phone mode
    # (crash / boot), display.bin restores that wrong mode. Force the recorded baseline.
    if ([SSNative]::Current($dev) -ne $meta.modeBefore) {
        $pmodeFallback = Parse-ModeString $meta.modeBefore
        if ($null -ne $pmodeFallback) {
            $frc = [SSNative]::SetMode($dev, $pmodeFallback.w, $pmodeFallback.h, $pmodeFallback.hz, $true)
            if ($frc -ne 0) {
                $bridgeFallback = [bool](Get-CfgValue (Get-GwenConfig) 'global.engine.bridgeEnabled' $true)
                if ($bridgeFallback) {
                    $brc = Invoke-BridgeMode -Width $pmodeFallback.w -Height $pmodeFallback.h -Hz $pmodeFallback.hz -Persist $true
                    if ($brc -eq 0) { $frc = 0 }
                }
            }
            Start-Sleep -Milliseconds 600
            Write-GwenLog ("END forced baseline mode {0}: rc={1} now={2}" -f $meta.modeBefore, $frc, [SSNative]::Current($dev))
        }
    }

    # First pass right away: the desktop already reflows icons when the mode
    # changes, so snap them back before the slower text-scale/explorer work.
    if ($meta.restoreIcons -ne $false) {
        try {
            $fast = Restore-IconPositions -Src $sd -Fast
            if ($null -ne $fast) {
                Write-GwenLog ("END icons fast pass: matched={0}/{1} moved={2}" -f $fast.matched, $fast.total, $fast.moved)
            }
        } catch { }
    }


    # Explorer restart only when the text scale really changes (see Begin); it is
    # the main thing that makes the shell re-flow icons.
    $tsBeforeRestore = (Get-TextScale).value
    try { Restore-TextScale -State $meta.textScale } catch { }
    if ([int](Get-TextScale).value -ne [int]$tsBeforeRestore) {
        Stop-Explorer
        Start-Explorer
        Start-Sleep -Milliseconds 300
        Write-GwenLog ("END text scale {0} -> {1} (explorer restarted)" -f $tsBeforeRestore, (Get-TextScale).value)
    }

    # explorer may have reset the view flags on start-up
    $flagsAfter = $null
    try { $flagsAfter = Restore-DesktopViewFlags -State $meta.desktop } catch { }
    if ($null -ne $flagsAfter -and ($flagsAfter.fflagsChanged -or $flagsAfter.styleChanged)) {
        Write-GwenLog ("END desktop view flags re-restored (fflags={0}, style={1})" -f $flagsAfter.fflagsChanged, $flagsAfter.styleChanged)
    }

    try { if (Restore-TaskbarState -State $meta.taskbar) { Write-GwenLog 'END taskbar auto-hide restored' } } catch { }

    $posResult = $null
    if ($meta.restoreIcons -ne $false) {
        try { $posResult = Restore-IconPositions -Src $sd } catch { }
    }
    if ($null -ne $posResult) {
        Write-GwenLog ("END icons: moved={0} attempts={1} matched={2}/{3}" -f $posResult.moved, $posResult.attempts, $posResult.matched, $posResult.total)
    }

    # If the stream snapshot was not taken on the real desktop mode (leftover phone mode), its
    # icon coordinates are useless. Fall back to the stable desktop layout captured at the last
    # good stream end.
    $snapshotMatchedBaseline = ([string]$meta.snapshotMode -eq [string]$meta.modeBefore)
    if ($meta.restoreIcons -ne $false -and $null -ne $posResult -and $posResult.total -gt 0 -and (($posResult.total - $posResult.matched) -gt 1)) {
        $stableDir = Join-Path $script:StateDir 'desktop-icons'
        if ((Test-Path (Join-Path $stableDir 'iconpos.json')) -and ($stableDir -ne $sd)) {
            $stableResult = $null
            try { $stableResult = Restore-IconPositions -Src $stableDir } catch { }
            if ($null -ne $stableResult) {
                Write-GwenLog ("END icons fallback from stable desktop layout: matched={0}/{1} moved={2}" -f $stableResult.matched, $stableResult.total, $stableResult.moved)
                if ($stableResult.matched -ge ($stableResult.total - 1)) { $posResult = $stableResult }
            }
        }
    }

    # Keep the stable desktop layout up to date (only when the snapshot really was the desktop mode).
    if ($meta.restoreIcons -ne $false -and $null -ne $posResult -and $posResult.total -gt 0 -and (($posResult.total - $posResult.matched) -le 1) -and $snapshotMatchedBaseline) {
        try {
            if (Test-Path (Join-Path $sd 'iconpos.json')) {
                $stableDir2 = Join-Path $script:StateDir 'desktop-icons'
                New-Item -ItemType Directory -Force -Path $stableDir2 | Out-Null
                Copy-Item (Join-Path $sd 'iconpos.json') (Join-Path $stableDir2 'iconpos.json') -Force
                Write-GwenLog 'END stable desktop icon layout updated'
            }
        } catch { }
    }

    $modeNow = [SSNative]::Current($dev)
    $tsNow = Get-TextScale
    $modeOk = ($modeNow -eq $meta.modeBefore)
    $tsOk = ($tsNow.value -eq [int]$meta.textScale.value)
    $iconsOk = $true
    if ($null -ne $posResult -and $posResult.total -gt 0) { $iconsOk = (($posResult.total - $posResult.matched) -le 1) }

    $verdict = 'OK'
    if (-not ($modeOk -and $iconsOk -and $tsOk)) { $verdict = 'PARTIAL' }
    Write-GwenLog ("END verify: mode={0} icons={1} ({2}/{3}) textScale={4} -> {5} in {6:N1}s" -f $modeOk, $iconsOk, $(if ($posResult) { $posResult.matched } else { 0 }), $(if ($posResult) { $posResult.total } else { 0 }), $tsOk, $verdict, ((Get-Date) - $t0).TotalSeconds)

    # Save the confirmed desktop mode as the baseline and make sure Windows persists it, so a
    # later reboot cannot come up at the phone resolution.
    if ($modeOk) {
        try {
            $null = Write-DesktopBaseline -Mode $meta.modeBefore -SnapshotId ([string]$meta.id)
            $pmode = Parse-ModeString $meta.modeBefore
            if ($null -ne $pmode) {
                $prc = [SSNative]::SetMode($dev, $pmode.w, $pmode.h, $pmode.hz, $true)
                if ($prc -ne 0) { Write-GwenLog ('END persist desktop mode rc={0}' -f $prc) }
            }
            Remove-LastStreamMode
        } catch {
            Write-GwenLog ('END baseline save failed: ' + $_.Exception.Message)
        }
    }

    $result = [ordered]@{
        finishedAt  = (Get-Date).ToString('o')
        seconds     = [math]::Round(((Get-Date) - $t0).TotalSeconds, 1)
        modeOk      = $modeOk
        iconsOk     = $iconsOk
        iconMatched = $(if ($posResult) { $posResult.matched } else { 0 })
        iconTotal   = $(if ($posResult) { $posResult.total } else { 0 })
        textScaleOk = $tsOk
        verdict     = $verdict
    }
    $result | ConvertTo-Json -Depth 6 | Set-Content -Path (Join-Path $sd 'result.json') -Encoding UTF8

    # Always let the watcher re-check ~5s later: the shell sometimes re-flows the
    # icons asynchronously right after the mode / explorer changes.
    $iconsClean = ($null -ne $posResult -and $posResult.total -gt 0 -and (($posResult.total - $posResult.matched) -le 1))
    $lockedNow = $false
    try { $lockedNow = [SSNative]::IsLocked() } catch { }
    if ($true) {
        [ordered]@{
            src     = $sd
            at      = (Get-Date).ToString('o')
            locked  = $lockedNow
            tries   = 0
            matched = $(if ($posResult) { $posResult.matched } else { 0 })
            total   = $(if ($posResult) { $posResult.total } else { 0 })
        } | ConvertTo-Json | Set-Content -Path $script:PendingIcons -Encoding UTF8
        Write-GwenLog ("END icons pending re-verify (locked={0}, clean={1})" -f $lockedNow, $iconsClean)
    } else {
        Remove-Item -Path $script:PendingIcons -Force -ErrorAction SilentlyContinue
    }

    Remove-Item -Path $script:InflightPath -Force -ErrorAction SilentlyContinue
    Set-LastEvent '串流结束，已还原'
    if ($verdict -ne 'OK') { return 4 }
    return 0
}

function Get-StatusObject {
    $dev = [SSNative]::PrimaryDevice()
    $mode = [SSNative]::Current($dev)
    $ts = Get-TextScale
    $tb = $false
    try { $tb = [SSAppbar]::IsAutoHide() } catch { }
    $locked = $false
    try { $locked = [SSNative]::IsLocked() } catch { }
    $bridge = Get-BridgeState
    $cfg = Get-GwenConfig
    $logPath = Get-StreamLogPath -Cfg $cfg
    $inflight = Test-Path $script:InflightPath
    $deviceName = ''
    if ($inflight) {
        try {
            $m = Get-Content -Path $script:InflightPath -Raw -Encoding UTF8 | ConvertFrom-Json
            if ($m.device) { $deviceName = [string]$m.device }
        } catch { }
    }
    return [ordered]@{
        updatedAt       = (Get-Date).ToString('o')
        engineRunning   = (Get-EngineRunning)
        inflight        = $inflight
        deviceName      = $deviceName
        mode            = $mode
        textScale       = [int]$ts.value
        taskbarAutoHide = [bool]$tb
        locked          = [bool]$locked
        bridgeAlive     = [bool]$bridge.alive
        bridgeInstalled = [bool]$bridge.installed
        sunshinePath    = [string]$logPath
        sunshineFound   = [bool]($logPath -and (Test-Path $logPath))
        lastEvent       = (Get-LastEvent)
        version         = $script:GwenVersion
    }
}

function Invoke-Status {
    $s = Get-StatusObject
    Write-GwenStatus -Status $s
    if ($Json) { [Console]::Out.WriteLine(($s | ConvertTo-Json -Depth 6)) }
    return 0
}

function Invoke-Modes {
    $dev = [SSNative]::PrimaryDevice()
    $seen = @{}
    $list = New-Object System.Collections.ArrayList
    foreach ($m in [SSNative]::Modes($dev)) {
        $p = $m -split 'x|@'
        if ($p.Length -lt 3) { continue }
        $w = [int]$p[0]; $h = [int]$p[1]; $f = [int]$p[2]
        if ($w -le 0 -or $h -le 0 -or $f -le 0) { continue }
        $key = '{0}x{1}@{2}' -f $w, $h, $f
        if ($seen.ContainsKey($key)) { continue }
        $seen[$key] = $true
        $null = $list.Add([pscustomobject]@{
            text   = $key
            width  = $w
            height = $h
            hz     = $f
            pixels = [int64]$w * [int64]$h
        })
    }
    $sorted = @($list | Sort-Object -Property @{Expression = 'pixels'; Descending = $true }, @{Expression = 'hz'; Descending = $true })
    if ($Json) {
        $out = @($sorted | ForEach-Object { [ordered]@{ text = $_.text; width = $_.width; height = $_.height; hz = $_.hz } })
        [Console]::Out.WriteLine((ConvertTo-Json -InputObject $out -Depth 4))
    } else {
        $sorted | ForEach-Object { $_.text }
    }
    return 0
}

function Invoke-StartEngine {
    # Starting detection always clears the "paused" marker first so the watcher
    # does not exit on its own startup check.
    try { Remove-Item -Path $script:PausedFile -Force -ErrorAction SilentlyContinue } catch { }
    try { Remove-Item -Path $script:StopRequestFile -Force -ErrorAction SilentlyContinue } catch { }
    if (Get-EngineRunning) {
        Write-GwenLog 'StartEngine: already running'
        return 0
    }
    $vbs = Join-Path $script:EngineRoot 'Start-Watcher.vbs'
    if (Test-Path $vbs) {
        Start-Process -FilePath 'wscript.exe' -ArgumentList ('"' + $vbs + '"') -WindowStyle Hidden | Out-Null
    } else {
        Start-Process -FilePath 'powershell.exe' -ArgumentList @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-WindowStyle', 'Hidden', '-File', (Join-Path $script:EngineRoot 'Gwen.Watcher.ps1')) -WindowStyle Hidden | Out-Null
    }
    for ($i = 0; $i -lt 20; $i++) {
        Start-Sleep -Milliseconds 300
        if (Get-EngineRunning) { break }
    }
    $ok = Get-EngineRunning
    Write-GwenLog ("StartEngine: " + $(if ($ok) { 'ok' } else { 'no heartbeat yet' }))
    if ($Json) { [Console]::Out.WriteLine((([ordered]@{ started = $ok; running = $ok }) | ConvertTo-Json)) }
    if ($ok) { return 0 } else { return 1 }
}

function Invoke-StopEngine {
    $wpid = 0
    if (Test-Path $script:WatcherPidFile) {
        try { $wpid = [int]((Get-Content -Path $script:WatcherPidFile -Raw -Encoding UTF8).Trim()) } catch { $wpid = 0 }
    }
    # Markers first. The pause marker keeps the login autostart and the watchdog
    # from bringing the watcher back; the stop request lets a watcher we cannot
    # kill directly (e.g. it was started elevated) exit on its own poll loop.
    try { Set-Content -Path $script:PausedFile -Value (Get-Date).ToString('o') -Encoding UTF8 } catch { }
    try { Set-Content -Path $script:StopRequestFile -Value (Get-Date).ToString('o') -Encoding UTF8 } catch { }
    if ($wpid -gt 0) {
        $p = Get-Process -Id $wpid -ErrorAction SilentlyContinue
        if ($p -and $p.ProcessName -eq 'powershell') {
            Stop-Process -Id $wpid -Force -ErrorAction SilentlyContinue
            Write-GwenLog ("StopEngine: killed watcher pid {0}" -f $wpid)
        }
    }
    for ($i = 0; $i -lt 20; $i++) {
        Start-Sleep -Milliseconds 250
        if (-not (Get-EngineRunning)) { break }
    }
    $still = Get-EngineRunning
    try { Remove-Item -Path $script:StopRequestFile -Force -ErrorAction SilentlyContinue } catch { }
    # Flip status.json right away: the old heartbeat stays "fresh" for ~15s and
    # the UI would otherwise keep showing "running" after the user pressed stop.
    try {
        if (Test-Path $script:StatusPath) {
            $st = Get-Content -Path $script:StatusPath -Raw -Encoding UTF8 | ConvertFrom-Json
            if ($null -ne $st) {
                $st | Add-Member -NotePropertyName engineRunning -NotePropertyValue ([bool]$still) -Force
                $st | Add-Member -NotePropertyName updatedAt -NotePropertyValue ((Get-Date).ToString('o')) -Force
                $st | ConvertTo-Json -Depth 6 | Set-Content -Path $script:StatusPath -Encoding UTF8
            }
        }
    } catch { }
    Write-GwenLog ('StopEngine: running=' + [bool]$still)
    if ($Json) { [Console]::Out.WriteLine((([ordered]@{ running = [bool]$still; paused = $true }) | ConvertTo-Json)) }
    return 0
}

function Invoke-DetectClient {
    # Report the most recent client address (pairing capture first). The UI uses
    # this to bind a freshly added device profile to the phone that just paired.
    $info = Get-RecentClientIp -MaxAgeSeconds 900
    if ($Json) {
        $out = [ordered]@{ ok = [bool]($null -ne $info); ip = ''; source = ''; at = '' }
        if ($info) { $out.ip = $info.ip; $out.source = $info.source; $out.at = $info.at }
        [Console]::Out.WriteLine((ConvertTo-Json -InputObject $out))
    } else {
        if ($info) { Write-Output $info.ip } else { Write-Output '' }
    }
    if ($info) { return 0 } else { return 1 }
}

function Invoke-FixIcons {
    if (-not (Test-Path $script:PendingIcons)) { return 0 }
    $p = $null
    try { $p = Get-Content -Path $script:PendingIcons -Raw -Encoding UTF8 | ConvertFrom-Json } catch { }
    if ($null -eq $p -or -not (Test-Path (Join-Path $p.src 'iconpos.json'))) {
        Remove-Item -Path $script:PendingIcons -Force -ErrorAction SilentlyContinue
        return 0
    }
    $locked = $false
    try { $locked = [SSNative]::IsLocked() } catch { }
    if ($locked) { return 0 }

    $tries = 0
    if ($null -ne $p.tries) { $tries = [int]$p.tries }
    if ($tries -ge 40) {
        Write-GwenLog 'FixIcons: giving up after 40 attempts'
        Remove-Item -Path $script:PendingIcons -Force -ErrorAction SilentlyContinue
        return 0
    }
    $r = $null
    try { $r = Restore-IconPositions -Src $p.src } catch { }
    $bad = 999
    if ($null -ne $r -and $r.total -gt 0) { $bad = $r.total - $r.matched }
    if ($bad -le 1) {
        Write-GwenLog ("FixIcons: layout back in place ({0}/{1})" -f $r.matched, $r.total)
        Remove-Item -Path $script:PendingIcons -Force -ErrorAction SilentlyContinue
        return 0
    }
    $p.tries = $tries + 1
    $p | ConvertTo-Json -Depth 4 | Set-Content -Path $script:PendingIcons -Encoding UTF8
    Write-GwenLog ("FixIcons: still not settled ({0}/{1})" -f $(if ($r) { $r.matched } else { 0 }), $(if ($r) { $r.total } else { 0 }))
    return 4
}

function Invoke-Monitor {
    # Apply "turn the monitor off while streaming" to the *current* stream. Called by
    # the watcher whenever config.json changes, so toggling the option in the UI takes
    # effect immediately even mid-stream (no need to wait for the next stream).
    $cfg = Get-GwenConfig
    $want = [bool](Get-CfgValue $cfg 'global.engine.monitorOff' $false)
    $monitorStateFile = Join-Path $script:StateDir 'monitor-off.json'
    if (-not (Test-Path $script:InflightPath)) {
        if ((Get-MonitorOffKeeperPid) -gt 0 -or (Test-Path $monitorStateFile)) {
            Stop-ScreenOffForStream
            Write-GwenLog 'MONITOR: no stream inflight, stopped stray keeper and restored the monitor input'
        }
        return 0
    }
    if ($want) {
        $pref = [int](Get-CfgValue $cfg 'global.engine.monitorBlankInput' 0)
        $keeperPid = Get-MonitorOffKeeperPid
        $state = Read-MonitorInputState
        $needSwitch = $false
        if ($keeperPid -gt 0 -and $pref -gt 0 -and $null -ne $state -and $state.original -ne $pref -and $state.target -ne $pref) {
            $needSwitch = $true
        }
        if ($needSwitch) {
            Write-GwenLog ('MONITOR: preferred blank input changed to 0x{0:x} - re-blanking' -f $pref)
            Stop-ScreenOffForStream
            $newPid = Start-ScreenOffForStream
            if ($newPid -gt 0) { Write-GwenLog 'MONITOR: re-blanked with the new preferred input' }
        } elseif ($keeperPid -gt 0) {
            Write-GwenLog ('MONITOR: keep-off already active (pid={0})' -f $keeperPid)
        } else {
            $newPid = Start-ScreenOffForStream
            if ($newPid -gt 0) { Write-GwenLog 'MONITOR: option enabled during stream - screen blanked now' }
        }
    } else {
        Stop-ScreenOffForStream
        Write-GwenLog 'MONITOR: option disabled during stream - screen restored'
    }
    return 0
}

function Invoke-InitDesktop {
    # Called at watcher startup. IMPORTANT: this must never change the display mode - the
    # user asked that resolution only changes while streaming. It only reports the current
    # mode vs. the stored baseline and seeds a baseline if none exists yet.
    if (Test-Path $script:InflightPath) {
        Write-GwenLog 'INIT: stream inflight - skip desktop report'
        return 0
    }
    $cfg = Get-GwenConfig
    $dev = [SSNative]::PrimaryDevice()
    if ($dev -eq 'ERR') { return 0 }
    $info = Ensure-DesktopBaseline -Cfg $cfg -Dev $dev
    $cur = [SSNative]::Current($dev)
    if ($cur -eq $info.mode) {
        Write-GwenLog ('INIT desktop ok: {0} (no change)' -f $cur)
    } else {
        Write-GwenLog ('INIT desktop report: current={0} baseline={1} (leaving display untouched)' -f $cur, $info.mode)
    }
    if ($Json) {
        [Console]::Out.WriteLine((([ordered]@{ baseline = $info.mode; current = $cur; changed = $false }) | ConvertTo-Json))
    }
    return 0
}
function Invoke-MonitorInputs {
    # Report DDC input information for the settings page (which inputs can be used for
    # the "blank the monitor while streaming" feature).
    $cfg = Get-GwenConfig
    $preferred = [int](Get-CfgValue $cfg 'global.engine.monitorBlankInput' 0)
    $info = Get-MonitorInputsInfo
    $info['preferred'] = $preferred
    if ($Json) {
        [Console]::Out.WriteLine(($info | ConvertTo-Json -Depth 5))
    } else {
        [Console]::Out.WriteLine(('current={0} preferred={1} ok={2} reason={3}' -f $info.current, $preferred, $info.ok, $info.reason))
        foreach ($item in @($info.supported)) {
            [Console]::Out.WriteLine(('{0} = {1}' -f $item.value, $item.name))
        }
    }
    return 0
}

$code = 0
switch ($Action) {
    'Begin'   { $code = Invoke-Begin -DeviceId $DeviceId -Force:$Force }
    'End'     { $code = Invoke-End }
    'Status'  { $code = Invoke-Status }
    'Modes'   { $code = Invoke-Modes }
    'StartEngine' { $code = Invoke-StartEngine }
    'StopEngine'  { $code = Invoke-StopEngine }
    'DetectClient' { $code = Invoke-DetectClient }
    'FixIcons'    { $code = Invoke-FixIcons }
    'Monitor'     { $code = Invoke-Monitor }
    'MonitorInputs' { $code = Invoke-MonitorInputs }
    'InitDesktop' { $code = Invoke-InitDesktop }
    'DetectSunshine' {
        $p = Find-SunshineLog
        if ($Json) { [Console]::Out.WriteLine((([ordered]@{ path = $p; found = [bool]$p }) | ConvertTo-Json)) } else { Write-Output $p }
        $code = $(if ($p) { 0 } else { 1 })
    }
}
if ($env:GWEN_INPROC -ne '1') { exit $code }

