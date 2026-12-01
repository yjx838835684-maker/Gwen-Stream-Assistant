# Desktop icon layout snapshot / restore. ASCII only.
. (Join-Path $PSScriptRoot 'iconsync.ps1')
$script:ShellKey   = 'HKCU\Software\Microsoft\Windows\Shell'
$script:BagPath    = 'HKCU:\Software\Microsoft\Windows\Shell\Bags\1\Desktop'
$script:WMetrics   = 'HKCU:\Control Panel\Desktop\WindowMetrics'

function Invoke-Reg {
    # reg.exe prints its success message on stderr, which would become a
    # terminating error under $ErrorActionPreference='Stop'. Run it in
    # Continue scope and report the real exit code instead.
    param([string[]]$Arguments)
    $prev = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        & reg.exe @Arguments 2>&1 | Out-Null
        return $LASTEXITCODE
    } finally {
        $ErrorActionPreference = $prev
    }
}

function Get-ExplorerProcess {
    Get-Process -Name explorer -ErrorAction SilentlyContinue
}

function Stop-Explorer {
    # Windows respawns explorer almost immediately, so waiting for the process to
    # disappear just burns seconds - kill it and let the shell come back.
    $p = Get-ExplorerProcess
    if ($p) { $p | Stop-Process -Force -ErrorAction SilentlyContinue }
    Start-Sleep -Milliseconds 500
}

function Start-Explorer {
    if (-not (Get-ExplorerProcess)) { Start-Process explorer.exe -ErrorAction SilentlyContinue | Out-Null }
    Start-Sleep -Milliseconds 800
}

function Get-IconBagHash {
    # Hash every value of the Desktop bag. Windows 11 keeps icon positions in
    # IconLayouts (binary) instead of the old ItemPos<W>x<H> values, so hash all
    # payloads rather than guessing the layout format.
    try {
        $item = Get-Item -Path $script:BagPath -ErrorAction Stop
        $mem = New-Object System.IO.MemoryStream
        $sw = New-Object System.IO.BinaryWriter($mem)
        $names = @($item.Property | Sort-Object)
        foreach ($n in $names) {
            $v = $item.GetValue($n)
            $nb = [System.Text.Encoding]::UTF8.GetBytes($n)
            $sw.Write($nb.Length); $sw.Write($nb)
            if ($v -is [byte[]]) {
                $sw.Write([int]1); $sw.Write($v.Length); $sw.Write($v)
            } else {
                $sb = [System.Text.Encoding]::UTF8.GetBytes([string]$v)
                $sw.Write([int]2); $sw.Write($sb.Length); $sw.Write($sb)
            }
        }
        $sw.Flush()
        $bytes = $mem.ToArray()
        $sw.Close(); $mem.Close()
        if ($bytes.Length -eq 0) { return 'EMPTY' }
        $sha = [System.Security.Cryptography.SHA256]::Create()
        $hash = $sha.ComputeHash($bytes)
        return ([BitConverter]::ToString($hash) -replace '-', '').Substring(0, 16)
    } catch {
        return "ERR:$($_.Exception.Message)"
    }
}

function Get-IconBagInfo {
    $bag = Get-ItemProperty -Path $script:BagPath -ErrorAction SilentlyContinue
    $wm  = Get-ItemProperty -Path $script:WMetrics -ErrorAction SilentlyContinue
    $count = 0
    try {
        $it = Get-Item $script:BagPath
        $count = @($it.Property | Where-Object { $_ -like 'ItemPos*' }).Count
        if ($null -ne $it.GetValue('IconLayouts')) { $count = [Math]::Max($count, 1) }
    } catch { }

    $iconSize = $null
    if ($null -ne $bag -and $null -ne $bag.IconSize) { $iconSize = [int]$bag.IconSize }
    $spacing = $null
    if ($null -ne $wm -and $null -ne $wm.IconSpacing) { $spacing = [int]$wm.IconSpacing }
    $vspacing = $null
    if ($null -ne $wm -and $null -ne $wm.IconVerticalSpacing) { $vspacing = [int]$wm.IconVerticalSpacing }

    return [ordered]@{
        bagHash      = Get-IconBagHash
        itemPosKeys  = $count
        iconSize     = $iconSize
        iconSpacing  = $spacing
        iconVSpacing = $vspacing
    }
}

function Save-IconLayout {
    param([Parameter(Mandatory = $true)][string]$Dest)
    New-Item -ItemType Directory -Force -Path $Dest | Out-Null
    $e1 = Invoke-Reg @('export', "$($script:ShellKey)\Bags", (Join-Path $Dest 'bags.reg'), '/y')
    $e2 = Invoke-Reg @('export', "$($script:ShellKey)\BagMRU", (Join-Path $Dest 'bagmru.reg'), '/y')
    $info = Get-IconBagInfo
    if ($e1 -ne 0) { Write-Host "[icons] warn: bags export exit=$e1" }
    if ($e2 -ne 0) { Write-Host "[icons] warn: bagmru export exit=$e2" }
    $info | ConvertTo-Json | Set-Content -Path (Join-Path $Dest 'icons.json') -Encoding UTF8
    return $info
}

function Restore-IconLayout {
    param(
        [Parameter(Mandatory = $true)][string]$Src,
        $Info = $null
    )
    if (-not $Info) {
        $Info = Get-Content -Path (Join-Path $Src 'icons.json') -Raw -ErrorAction SilentlyContinue | ConvertFrom-Json
    }
    Stop-Explorer
    $bagsReg = Join-Path $Src 'bags.reg'
    $bagMruReg = Join-Path $Src 'bagmru.reg'
    if (Test-Path $bagsReg) {
        $rc = Invoke-Reg @('import', $bagsReg)
        Write-Host ("[icons] bags import exit={0}" -f $rc)
    }
    if (Test-Path $bagMruReg) {
        $rc = Invoke-Reg @('import', $bagMruReg)
        Write-Host ("[icons] bagmru import exit={0}" -f $rc)
    }
    if ($Info) {
        if ($null -ne $Info.iconSize) {
            Set-ItemProperty -Path $script:BagPath -Name IconSize -Value ([int]$Info.iconSize) -ErrorAction SilentlyContinue
        }
        if ($null -ne $Info.iconSpacing) {
            Set-ItemProperty -Path $script:WMetrics -Name IconSpacing -Value ([int]$Info.iconSpacing) -ErrorAction SilentlyContinue
        }
        if ($null -ne $Info.iconVSpacing) {
            Set-ItemProperty -Path $script:WMetrics -Name IconVerticalSpacing -Value ([int]$Info.iconVSpacing) -ErrorAction SilentlyContinue
        }
    }
    Start-Explorer
}

function Save-IconPositions {
    param([Parameter(Mandatory = $true)][string]$Dest)
    $pos = [SSIcons]::Snapshot()
    if ($null -eq $pos) { return $null }
    $pos | ConvertTo-Json | Set-Content -Path (Join-Path $Dest 'iconpos.json') -Encoding UTF8
    return $pos
}

function Get-IconMismatch {
    param([string[]]$Current, [string[]]$Want)
    # Duplicate display names exist (two KANALI shortcuts), so wanted positions are
    # queued per name and consumed in list order - the same pairing Apply() uses.
    $wantQ = @{}
    $total = 0
    foreach ($line in $Want) {
        $p = $line -split '\|'
        if ($p.Length -lt 3) { continue }
        $total++
        if (-not $wantQ.ContainsKey($p[0])) { $wantQ[$p[0]] = New-Object System.Collections.Queue }
        [void]$wantQ[$p[0]].Enqueue("$($p[1]),$($p[2])")
    }
    $bad = @()
    foreach ($line in $Current) {
        $p = $line -split '\|'
        if ($p.Length -lt 3) { continue }
        if (-not $wantQ.ContainsKey($p[0]) -or $wantQ[$p[0]].Count -eq 0) { continue }
        $target = $wantQ[$p[0]].Dequeue()
        if ("$($p[1]),$($p[2])" -ne $target) { $bad += ($p[0] + ' want ' + $target + ' got ' + $p[1] + ',' + $p[2]) }
    }
    foreach ($k in @($wantQ.Keys)) { if ($wantQ[$k].Count -gt 0) { $bad += ('(' + $k + ' missing x' + $wantQ[$k].Count + ')') } }
    return [ordered]@{ total = $total; bad = $bad }
}

function Get-IconCellSize {
    # 当前桌面图标格子大小（像素）。优先问 ListView，拿不到再读 WindowMetrics。
    $cw = 0
    $ch = 0
    try {
        $sp = [SSIcons]::GetItemSpacing()
        if ($sp -and $sp.Length -ge 2) { $cw = [int]$sp[0]; $ch = [int]$sp[1] }
    } catch { }
    if ($cw -lt 32 -or $cw -gt 1024) { $cw = 0 }
    if ($ch -lt 32 -or $ch -gt 1024) { $ch = 0 }
    if ($cw -le 0 -or $ch -le 0) {
        try {
            $m = Get-ItemProperty -Path 'HKCU:\Control Panel\Desktop\WindowMetrics' -ErrorAction SilentlyContinue
            if ($m) {
                if ($cw -le 0 -and $m.IconSpacing) { $cw = [int][Math]::Round([Math]::Abs([int]$m.IconSpacing) * 96.0 / 1440.0) }
                if ($ch -le 0 -and $m.IconVerticalSpacing) { $ch = [int][Math]::Round([Math]::Abs([int]$m.IconVerticalSpacing) * 96.0 / 1440.0) }
            }
        } catch { }
    }
    if ($cw -lt 32 -or $cw -gt 1024) { $cw = 96 }
    if ($ch -lt 32 -or $ch -gt 1024) { $ch = 96 }
    return [ordered]@{ width = $cw; height = $ch; source = 'listview' }
}

function Adapt-IconPositions {
    # 串流分辨率变化后的图标处理。原则：能不动就绝不动。
    #   1) 如果原来的图标像素坐标在新桌面里全部放得下（含图标格子），原样返回：
    #      串流期间桌面布局与串流前完全一致，不做任何重排；
    #   2) 放不下时才重排：保持原来从左到右、从上到下的阅读顺序，从左上角开始
    #      按当前真实图标间距铺列（与 Windows 原生排布一致），不再把图标堆到屏幕中间；
    #   3) 细长屏自动减少每列行数、增加列数，保证不重叠、不越界。
    # 串流结束时仍由 Restore-IconPositions 恢复原始像素位置。
    param(
        [string[]]$Positions,
        [int]$FromWidth,
        [int]$FromHeight,
        [int]$ToWidth,
        [int]$ToHeight,
        [int]$CellWidth,
        [int]$CellHeight
    )
    if (-not $Positions -or $Positions.Count -eq 0) { return @() }
    if ($FromWidth -le 0 -or $FromHeight -le 0 -or $ToWidth -le 0 -or $ToHeight -le 0) { return $Positions }
    $margin = 8
    if ($CellWidth -lt 32 -or $CellWidth -gt 1024) { $CellWidth = 96 }
    if ($CellHeight -lt 32 -or $CellHeight -gt 1024) { $CellHeight = 96 }
    $items = New-Object System.Collections.Generic.List[object]
    foreach ($line in $Positions) {
        $p = $line -split '\|'
        if ($p.Length -lt 3) { continue }
        $x = 0
        $y = 0
        if (-not [int]::TryParse($p[1], [ref]$x)) { continue }
        if (-not [int]::TryParse($p[2], [ref]$y)) { continue }
        $items.Add([pscustomobject]@{ name = $p[0]; x = $x; y = $y }) | Out-Null
    }
    if ($items.Count -eq 0) { return $Positions }
    # 原布局能否完整放进新桌面？只要全部图标（连同格子）都在可视范围内，就原样保留。
    $minX = [int]::MaxValue
    $minY = [int]::MaxValue
    $maxX = [int]::MinValue
    $maxY = [int]::MinValue
    foreach ($it in $items) {
        if ($it.x -lt $minX) { $minX = $it.x }
        if ($it.y -lt $minY) { $minY = $it.y }
        if ($it.x -gt $maxX) { $maxX = $it.x }
        if ($it.y -gt $maxY) { $maxY = $it.y }
    }
    if (($minX -ge 0) -and ($minY -ge 0) -and
        (($maxX + $CellWidth) -le ($ToWidth - $margin)) -and
        (($maxY + $CellHeight) -le ($ToHeight - $margin))) {
        return [string[]]$Positions
    }
    $order = @($items | Sort-Object x, y)
    $maxCols = [Math]::Max(1, [int][Math]::Floor(($ToWidth - 2 * $margin) / $CellWidth))
    $maxRows = [Math]::Max(1, [int][Math]::Floor(($ToHeight - 2 * $margin) / $CellHeight))
    if ($order.Count -gt ($maxCols * $maxRows)) {
        # 格子容量不够（极少见）：退回等比压缩，至少保证全部在屏幕内
        return Scale-IconPositions -Positions $Positions -FromWidth $FromWidth -FromHeight $FromHeight -ToWidth $ToWidth -ToHeight $ToHeight
    }
    $colsUsed = [int][Math]::Ceiling([double]$order.Count / [double]$maxRows)
    $rowsUsed = [Math]::Min($maxRows, $order.Count)
    # 从左上角开始排（Windows 原生列优先排布），不再水平/垂直居中。
    $startX = $margin
    $startY = $margin
    $result = New-Object System.Collections.Generic.List[string]
    for ($i = 0; $i -lt $order.Count; $i++) {
        $col = [int][Math]::Floor($i / $maxRows)
        $row = $i % $maxRows
        $px = $startX + $col * $CellWidth
        $py = $startY + $row * $CellHeight
        $result.Add(($order[$i].name + '|' + $px + '|' + $py)) | Out-Null
    }
    return [string[]]$result
}

function Scale-IconPositions {
    # Map snapshot coordinates (old desktop size) proportionally into the new
    # desktop size, so the layout looks the same during the stream instead of the
    # shell's "flow from top-left" rearrangement.
    param(
        [string[]]$Positions,
        [int]$FromWidth,
        [int]$FromHeight,
        [int]$ToWidth,
        [int]$ToHeight
    )
    if (-not $Positions -or $Positions.Count -eq 0) { return @() }
    if ($FromWidth -le 0 -or $FromHeight -le 0 -or $ToWidth -le 0 -or $ToHeight -le 0) { return $Positions }
    $rx = [double]$ToWidth / [double]$FromWidth
    $ry = [double]$ToHeight / [double]$FromHeight
    $out = New-Object System.Collections.Generic.List[string]
    foreach ($line in $Positions) {
        $p = $line -split '\|'
        if ($p.Length -lt 3) { continue }
        $x = 0
        $y = 0
        if (-not [int]::TryParse($p[1], [ref]$x) -or -not [int]::TryParse($p[2], [ref]$y)) {
            $out.Add($line) | Out-Null
            continue
        }
        $nx = [int][Math]::Round($x * $rx)
        $ny = [int][Math]::Round($y * $ry)
        $out.Add(($p[0] + '|' + $nx + '|' + $ny)) | Out-Null
    }
    return [string[]]$out
}

function Restore-IconPositions {
    param([Parameter(Mandatory = $true)][string]$Src, [switch]$Fast)
    $file = Join-Path $Src 'iconpos.json'
    if (-not (Test-Path $file)) { return $null }
    $want = [string[]](Get-Content -Path $file -Raw -Encoding UTF8 | ConvertFrom-Json)
    if ($null -eq $want -or $want.Count -eq 0) { return $null }

    if ($Fast) {
        # quick pass right after the mode switch so the user sees the layout snap
        # back before the slower text-scale / explorer re-init runs
        for ($i = 0; $i -lt 6; $i++) {
            if ([SSIcons]::FindDesktopListView() -ne [IntPtr]::Zero) {
                $probe = [SSIcons]::Snapshot()
                if ($null -ne $probe -and $probe.Count -gt 0) { break }
            }
            Start-Sleep -Milliseconds 100
        }
        $movedFast = 0
        try { $movedFast = [SSIcons]::Apply($want) } catch { }
        Start-Sleep -Milliseconds 250
        $checkFast = $null
        try { $checkFast = [SSIcons]::Snapshot() } catch { }
        $badFast = 999; $totalFast = $want.Count
        if ($null -ne $checkFast) {
            $mf = Get-IconMismatch -Current $checkFast -Want $want
            $badFast = $mf.bad.Count
            $totalFast = $mf.total
        }
        return [ordered]@{ moved = $movedFast; attempts = 1; matched = $totalFast - $badFast; total = $totalFast; missing = @(); fast = $true }
    }

    # The listview window exists before it is populated: wait until it actually has
    # items, otherwise Apply() moves nothing and the layout stays reflowed.
    $deadline = (Get-Date).AddSeconds(15)
    while ((Get-Date) -lt $deadline) {
        if ([SSIcons]::FindDesktopListView() -ne [IntPtr]::Zero) {
            $probe = [SSIcons]::Snapshot()
            if ($null -ne $probe -and $probe.Count -gt 0) { break }
        }
        Start-Sleep -Milliseconds 200
    }

    # Apply, then re-check until the layout stays put: the shell can reflow the
    # icons again shortly after a resolution change / explorer restart, which is
    # exactly how a "restored" layout ends up shifted again.
    $moved = 0
    $attempts = 0
    $lastBad = $null
    $lastTotal = 0
    $deadline = (Get-Date).AddSeconds(10)
    while ((Get-Date) -lt $deadline) {
        $rc = [SSIcons]::Apply($want)
        $attempts++
        if ($rc -gt 0) { $moved += $rc }
        if ($rc -eq -1 -or $rc -eq -2 -or $rc -eq -3) { break }
        Start-Sleep -Milliseconds 400
        $check = [SSIcons]::Snapshot()
        if ($null -eq $check) { break }
        $m = Get-IconMismatch -Current $check -Want $want
        $lastBad = $m.bad
        $lastTotal = $m.total
        if ($m.bad.Count -le 1) {
            Start-Sleep -Milliseconds 800
            $check2 = [SSIcons]::Snapshot()
            if ($null -ne $check2) {
                $m2 = Get-IconMismatch -Current $check2 -Want $want
                $lastBad = $m2.bad
                $lastTotal = $m2.total
                if ($m2.bad.Count -le 1) { break }
            }
        }
    }
    Start-Sleep -Milliseconds 150

    return [ordered]@{
        moved      = $moved
        attempts   = $attempts
        matched    = $lastTotal - $lastBad.Count
        total      = $lastTotal
        missing    = $lastBad
    }
}