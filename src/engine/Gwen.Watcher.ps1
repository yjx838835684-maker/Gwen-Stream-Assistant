# Gwen screen assistant - resident watcher.
# Detects a live Sunshine stream and switches the desktop layout automatically,
# restores it when the stream ends, and keeps status.json fresh for the UI.
# ASCII only.

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
. (Join-Path $root 'lib\config.ps1')
. (Join-Path $root 'lib\native.ps1')
. (Join-Path $root 'lib\taskbar.ps1')
. (Join-Path $root 'lib\textscale.ps1')
Initialize-GwenPaths

# Dev/test override: lets a test watcher run next to the installed one.
$mutexName = 'GwenEngineMutex'
if ($env:GWEN_MUTEX) { $mutexName = $env:GWEN_MUTEX }
$mutex = New-Object System.Threading.Mutex($false, $mutexName)
if (-not $mutex.WaitOne(0)) {
    Write-GwenLog 'watcher already running - exiting' -File $script:WatcherLog
    exit 0
}

# "Stop detection" in the UI writes this marker: the login autostart and the
# watchdog must then leave the watcher off until the user starts it again.
if (Test-Path $script:PausedFile) {
    Write-GwenLog 'detection paused by user - exiting' -File $script:WatcherLog
    exit 0
}
try { Remove-Item -Path $script:StopRequestFile -Force -ErrorAction SilentlyContinue } catch { }

$enginePath = Join-Path $root 'Gwen.Engine.ps1'
$cfg = Get-GwenConfig
$pollMs = [int](Get-CfgValue $cfg 'global.watch.pollMs' 600)
$startDebounce = [int](Get-CfgValue $cfg 'global.watch.startDebounceMs' 1000)
$stopDebounce = [int](Get-CfgValue $cfg 'global.watch.stopDebounceMs' 2000)
$procName = [string](Get-CfgValue $cfg 'global.watch.processName' 'sunshine')
$clientPorts = @(Get-CfgValue $cfg 'global.watch.clientPorts' @(48010))
if ($clientPorts.Count -eq 0) { $clientPorts = @(48010) }
# 47984/47989 carry the GameStream control channel: Moonlight also opens these
# while pairing and while fetching serverinfo. Counting them as "stream active"
# made the desktop resize the moment Sunshine popped its pairing request.
$streamPorts = @($clientPorts | Where-Object { $script:SunshineControlPorts -notcontains [int]$_ })
if ($streamPorts.Count -eq 0) { $streamPorts = @(48010) }
$script:lastPairIp = ''
$script:lastPairWrite = [datetime]::MinValue

# A pending pairing request keeps an HTTPS connection open while Sunshine waits
# for the PIN, so its address is reliable. The UI uses it to bind the new phone
# to its device profile.
function Save-PairClientIp {
    $clients = @(Get-TcpClients -Ports $script:SunshineControlPorts)
    if ($clients.Count -eq 0) { return }
    $ip = [string]$clients[0].ip
    if (-not $ip) { return }
    $now = Get-Date
    if ($ip -eq $script:lastPairIp -and (($now - $script:lastPairWrite).TotalSeconds -lt 3)) { return }
    try {
        [ordered]@{
            ip   = $ip
            port = [int]$clients[0].port
            at   = $now.ToString('o')
        } | ConvertTo-Json | Set-Content -Path $script:PairClientFile -Encoding UTF8
        $script:lastPairIp = $ip
        $script:lastPairWrite = $now
    } catch { }
}

function Get-ConfiguredLogPath {
    $p = [string](Get-CfgValue $cfg 'global.watch.logPath' 'auto')
    if (-not $p -or $p -eq 'auto') { return (Find-SunshineLog) }
    return $p
}

$script:streamLog = Get-ConfiguredLogPath
$script:logPos = 0
if ($script:streamLog -and (Test-Path $script:streamLog)) { $script:logPos = (Get-Item $script:streamLog).Length }
$script:logState = $false

function Read-NewLogLines {
    if (-not $script:streamLog -or -not (Test-Path $script:streamLog)) { return @() }
    try {
        $len = (Get-Item $script:streamLog).Length
        if ($len -lt $script:logPos) { $script:logPos = 0; $script:logState = $false }
        if ($len -eq $script:logPos) { return @() }
        $fs = [System.IO.File]::Open($script:streamLog, [System.IO.FileMode]::Open, [System.IO.FileAccess]::Read, [System.IO.FileShare]::ReadWrite)
        try {
            [void]$fs.Seek($script:logPos, [System.IO.SeekOrigin]::Begin)
            $sr = New-Object System.IO.StreamReader($fs, [System.Text.Encoding]::UTF8)
            $text = $sr.ReadToEnd()
            $script:logPos = $fs.Position
            return @($text -split "`r?`n")
        } finally { $fs.Close() }
    } catch { return @() }
}

# Get-NetTCPConnection goes through CIM and costs hundreds of ms per call, which
# showed up as a 4s delay between "CLIENT CONNECTED" and the layout switching.
# The .NET table is the same data in ~2ms.
function Get-EstablishedClients {
    return @(Get-TcpClients -Ports $streamPorts)
}

function Save-ClientIp {
    $clients = @(Get-EstablishedClients)
    if ($clients.Count -eq 0) { return }
    $c = $clients[0]
    $obj = @{ ip = $c.ip; at = (Get-Date).ToString('o'); port = $c.port }
    $obj | ConvertTo-Json | Set-Content -Path $script:ClientFile -Encoding UTF8
}

function Test-SetupConnection {
    return (@(Get-EstablishedClients).Count -gt 0)
}

function Get-StreamActive {
    $lines = Read-NewLogLines
    foreach ($l in $lines) {
        if ($l -match 'CLIENT CONNECTED') { $script:logState = $true }
        elseif ($l -match 'CLIENT DISCONNECTED') { $script:logState = $false }
    }
    $proc = Get-Process -Name $procName -ErrorAction SilentlyContinue
    if (-not $proc) { return $false }
    if (Test-SetupConnection) { return $true }
    return [bool]$script:logState
}

function Invoke-Action {
    param([string]$Action, [string]$DeviceId)
    $sw = [Diagnostics.Stopwatch]::StartNew()
    Write-GwenLog ("dispatch {0}" -f $Action) -File $script:WatcherLog
    $env:GWEN_INPROC = '1'
    try {
        if ($DeviceId) { & $enginePath -Action $Action -DeviceId $DeviceId | Out-Null }
        else { & $enginePath -Action $Action | Out-Null }
    } catch {
        Write-GwenLog ("dispatch {0} error: {1}" -f $Action, $_.Exception.Message) -File $script:WatcherLog
    } finally {
        $env:GWEN_INPROC = ''
    }
    Write-GwenLog ("dispatch {0} finished in {1:N1}s" -f $Action, $sw.Elapsed.TotalSeconds) -File $script:WatcherLog
}

function Update-Status {
    try {
        $dev = [SSNative]::PrimaryDevice()
        $mode = [SSNative]::Current($dev)
        $ts = Get-TextScale
        $tb = $false
        try { $tb = [SSAppbar]::IsAutoHide() } catch { }
        $locked = $false
        try { $locked = [SSNative]::IsLocked() } catch { }
        $bridge = Get-BridgeState
        $inflight = Test-Path $script:InflightPath
        $deviceName = ''
        if ($inflight) {
            try {
                $m = Get-Content -Path $script:InflightPath -Raw -Encoding UTF8 | ConvertFrom-Json
                if ($m.device) { $deviceName = [string]$m.device }
            } catch { }
        }
        Write-GwenStatus -Status ([ordered]@{
            engineRunning   = $true
            inflight        = $inflight
            deviceName      = $deviceName
            mode            = $mode
            textScale       = [int]$ts.value
            taskbarAutoHide = [bool]$tb
            locked          = [bool]$locked
            bridgeAlive     = [bool]$bridge.alive
            bridgeInstalled = [bool]$bridge.installed
            sunshinePath    = [string]$script:streamLog
            sunshineFound   = [bool]($script:streamLog -and (Test-Path $script:streamLog))
            lastEvent       = (Get-LastEvent)
        })
    } catch { }
}

Set-Content -Path $script:HeartbeatPath -Value (Get-Date).ToString('o') -Encoding UTF8 -ErrorAction SilentlyContinue
Set-Content -Path $script:WatcherPidFile -Value ([string]$PID) -Encoding UTF8 -ErrorAction SilentlyContinue
Write-GwenLog ("watcher started (log={0}, poll={1}ms)" -f $script:streamLog, $pollMs) -File $script:WatcherLog

# The UI also does this, but the watcher may start first (logon). The install
# registers GwenStartSunshine as a per-user elevated task, so this needs no UAC.
try {
    $svc = Get-Service -Name 'sunshineservice' -ErrorAction SilentlyContinue
    if ($svc -and $svc.Status -ne 'Running') {
        Write-GwenLog ('sunshine service is ' + $svc.Status + ' - starting it') -File $script:WatcherLog
        & schtasks.exe /Run /TN GwenStartSunshine 2>$null | Out-Null
        for ($i = 0; $i -lt 30; $i++) {
            Start-Sleep -Milliseconds 500
            $s2 = Get-Service -Name 'sunshineservice' -ErrorAction SilentlyContinue
            if ($s2 -and $s2.Status -eq 'Running') { break }
        }
        $s3 = Get-Service -Name 'sunshineservice' -ErrorAction SilentlyContinue
        Write-GwenLog ('sunshine service now: ' + $(if ($s3) { $s3.Status } else { 'missing' })) -File $script:WatcherLog
    }
} catch { }

# self-heal: a previous run died while still in stream layout
try {
    if ((Test-Path $script:InflightPath) -and -not (Get-StreamActive)) {
        Write-GwenLog 'stale inflight state at startup - restoring' -File $script:WatcherLog
        Invoke-Action 'End'; Update-Status
    }
    if (Test-Path (Join-Path $script:StateDir 'monitor-off.json')) {
        Write-GwenLog 'stale monitor-off state at startup - restoring monitor input' -File $script:WatcherLog
        Invoke-Action 'Monitor'; Update-Status
    }
    # heal a desktop left at a phone resolution by an interrupted stream / reboot
    Write-GwenLog 'startup: checking desktop resolution baseline' -File $script:WatcherLog
    Invoke-Action 'InitDesktop'; Update-Status
} catch { Write-GwenLog ("startup self-heal failed: {0}" -f $_.Exception.Message) -File $script:WatcherLog }

$streaming = (Test-Path $script:InflightPath)
$candidateStart = $null
$candidateStop = $null
$lastBeat = Get-Date
$lastStatus = [datetime]::MinValue
$lastFix = [datetime]::MinValue
$lastLogRetry = [datetime]::MinValue
$lastCfgCheck = [datetime]::MinValue
$lastMonitorCheck = [datetime]::MinValue
$cfgStamp = $null
try { if (Test-Path $script:ConfigPath) { $cfgStamp = (Get-Item $script:ConfigPath).LastWriteTime } } catch { }

while ($true) {
    try {
        # "Stop detection" may not be able to kill this process directly when it
        # was started elevated; the request file makes it exit on its own.
        if (Test-Path $script:StopRequestFile) {
            Remove-Item -Path $script:StopRequestFile -Force -ErrorAction SilentlyContinue
            Write-GwenLog 'stop requested by UI - exiting' -File $script:WatcherLog
            break
        }
        if (((Get-Date) - $lastBeat).TotalSeconds -gt 20) {
            Set-Content -Path $script:HeartbeatPath -Value (Get-Date).ToString('o') -Encoding UTF8 -ErrorAction SilentlyContinue
            $lastBeat = Get-Date
        }

        # hot reload: the UI rewrites config.json on every edit, and a resident
        # watcher that keeps its startup copy would apply stale device settings
        if (((Get-Date) - $lastCfgCheck).TotalSeconds -ge 2) {
            $lastCfgCheck = Get-Date
            try {
                $stamp = $null
                if (Test-Path $script:ConfigPath) { $stamp = (Get-Item $script:ConfigPath).LastWriteTime }
                if ($stamp -and $stamp -ne $cfgStamp) {
                    $cfgStamp = $stamp
                    $cfg = Get-GwenConfig
                    $pollMs = [int](Get-CfgValue $cfg 'global.watch.pollMs' 600)
                    $startDebounce = [int](Get-CfgValue $cfg 'global.watch.startDebounceMs' 1000)
                    $stopDebounce = [int](Get-CfgValue $cfg 'global.watch.stopDebounceMs' 2000)
                    $procName = [string](Get-CfgValue $cfg 'global.watch.processName' 'sunshine')
                    $clientPorts = @(Get-CfgValue $cfg 'global.watch.clientPorts' @(48010))
                    if ($clientPorts.Count -eq 0) { $clientPorts = @(48010) }
                    $streamPorts = @($clientPorts | Where-Object { $script:SunshineControlPorts -notcontains [int]$_ })
                    if ($streamPorts.Count -eq 0) { $streamPorts = @(48010) }
                    $np = Get-ConfiguredLogPath
                    if ($np -ne $script:streamLog) {
                        $script:streamLog = $np
                        if ($np -and (Test-Path $np)) { $script:logPos = (Get-Item $np).Length }
                    }
                    Write-GwenLog 'config reloaded' -File $script:WatcherLog
                    # "串流时关闭显示器" is applied live: if the user flips the option
                    # while a stream is running, start/stop the keep-off keeper now.
                    try {
                        if (Test-Path $script:InflightPath) {
                            Invoke-Action 'Monitor'
                            Update-Status
                        }
                    } catch { Write-GwenLog ("live monitor apply failed: {0}" -f $_.Exception.Message) -File $script:WatcherLog }
                }
            } catch { }
        }

        # re-detect the Sunshine log if it was not found at startup
        if ((-not $script:streamLog -or -not (Test-Path $script:streamLog)) -and ((Get-Date) - $lastLogRetry).TotalSeconds -gt 30) {
            $lastLogRetry = Get-Date
            $found = Get-ConfiguredLogPath
            if ($found -and (Test-Path $found)) {
                $script:streamLog = $found
                $script:logPos = (Get-Item $found).Length
                Write-GwenLog ("sunshine log found: {0}" -f $found) -File $script:WatcherLog
            }
        }

        # safety net: a leftover "monitor blanked" state must never survive without a stream
        if (((Get-Date) - $lastMonitorCheck).TotalSeconds -ge 15) {
            $lastMonitorCheck = Get-Date
            try {
                if (-not (Test-Path $script:InflightPath) -and (Test-Path (Join-Path $script:StateDir 'monitor-off.json'))) {
                    Write-GwenLog 'stale monitor-off state - restoring monitor input' -File $script:WatcherLog
                    Invoke-Action 'Monitor'; Update-Status
                }
            } catch { }
        }

        $active = $false
        try { $active = Get-StreamActive } catch { Write-GwenLog ("probe error: {0}" -f $_.Exception.Message) -File $script:WatcherLog }
        if ($active) { Save-ClientIp }
        try { Save-PairClientIp } catch { }

        if ($active) {
            $candidateStop = $null
            if ($streaming) {
                $candidateStart = $null
            } else {
                if ($null -eq $candidateStart) {
                    $candidateStart = Get-Date
                } elseif (((Get-Date) - $candidateStart).TotalMilliseconds -ge $startDebounce) {
                    Invoke-Action 'Begin'; Update-Status
                    $streaming = (Test-Path $script:InflightPath)
                    $candidateStart = $null
                }
            }
        } else {
            $candidateStart = $null
            if (-not $streaming) {
                $candidateStop = $null
                # after End the shell can still reflow icons; re-verify when unlocked
                if ((Test-Path $script:PendingIcons) -and ((Get-Date) - $lastFix).TotalSeconds -ge 5) {
                    $locked = $true
                    try { $locked = [SSNative]::IsLocked() } catch { }
                    if (-not $locked) {
                        $lastFix = Get-Date
                        Invoke-Action 'FixIcons'
                    }
                }
            } else {
                if ($null -eq $candidateStop) {
                    $candidateStop = Get-Date
                } elseif (((Get-Date) - $candidateStop).TotalMilliseconds -ge $stopDebounce) {
                    Invoke-Action 'End'; Update-Status
                    $streaming = $false
                    $candidateStop = $null
                }
            }
        }

        if (((Get-Date) - $lastStatus).TotalSeconds -ge 1.5) {
            $lastStatus = Get-Date
            Update-Status
        }
    } catch {
        Write-GwenLog ("loop error: {0}" -f $_.Exception.Message) -File $script:WatcherLog
        Start-Sleep -Seconds 2
    }
    Start-Sleep -Milliseconds $pollMs
}



