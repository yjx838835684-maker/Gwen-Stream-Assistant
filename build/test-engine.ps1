# Dev-only measurement: drive the engine through a fake Sunshine log and report
# how fast the layout switches and restores. ASCII only.
param([switch]$KeepRunning)

$ErrorActionPreference = 'Continue'
$eng = Join-Path (Split-Path -Parent $PSScriptRoot) 'src\engine'
$dev = Join-Path (Split-Path -Parent $PSScriptRoot) 'devdata'
$env:GWEN_DATA = $dev
$env:GWEN_MUTEX = 'GwenEngineMutexDev'   # run beside the installed watcher
$state = Join-Path $dev 'state'
$fake = Join-Path $dev 'fake.log'

function Stop-Watcher {
    $cim = Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" -ErrorAction SilentlyContinue
    foreach ($c in $cim) {
        if ($c.ProcessId -eq $PID) { continue }
        if ($c.CommandLine -and $c.CommandLine.Contains('Gwen.Watcher.ps1')) {
            Write-Host ('killing stale watcher pid ' + $c.ProcessId)
            Stop-Process -Id $c.ProcessId -Force -ErrorAction SilentlyContinue
        }
    }
}

function Read-Status {
    try { return (Get-Content (Join-Path $state 'status.json') -Raw -Encoding UTF8 | ConvertFrom-Json) } catch { return $null }
}

function Wait-Status([scriptblock]$cond, [int]$timeoutMs = 25000) {
    $sw = [Diagnostics.Stopwatch]::StartNew()
    while ($sw.ElapsedMilliseconds -lt $timeoutMs) {
        $s = Read-Status
        if ($s -and (& $cond $s)) { return [int]$sw.ElapsedMilliseconds }
        Start-Sleep -Milliseconds 100
    }
    return -1
}

Stop-Watcher
Remove-Item (Join-Path $state 'inflight.json'), (Join-Path $state 'icons-pending.json'), (Join-Path $state 'status.json'), (Join-Path $state 'heartbeat.txt'), (Join-Path $state 'watcher.pid') -Force -ErrorAction SilentlyContinue
Set-Content -Path $fake -Value '' -Encoding UTF8

& powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $eng 'Gwen.Engine.ps1') -Action End | Out-Null
Start-Sleep -Milliseconds 600
& powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $eng 'Gwen.Engine.ps1') -Action Status -Json | Out-Null
$base = Read-Status
Write-Host ('baseline mode : ' + $base.mode + '  textScale=' + $base.textScale)

& powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $eng 'Gwen.Engine.ps1') -Action StartEngine | Out-Null
$waited = Wait-Status { param($s) $s.engineRunning } 15000
Write-Host ('engine up after ' + $waited + 'ms')
Start-Sleep -Milliseconds 800

# ---------------------------------------------------------------- pairing guard
# A pairing request keeps an HTTPS connection open on 47984 while Sunshine waits
# for the PIN. That must be treated as "pairing", never as "streaming": the
# desktop layout has to stay untouched. We simulate it with a plain TCP client on
# this machine's LAN address (loopback addresses are filtered out on purpose).
function Get-LanIPv4 {
    foreach ($ip in Get-NetIPAddress -AddressFamily IPv4 -ErrorAction SilentlyContinue) {
        if ($ip.IPAddress -match '^(127\.|169\.254\.)') { continue }
        if ($ip.IPAddress -like '192.168.*' -or $ip.IPAddress -like '10.*' -or $ip.IPAddress -like '172.*') { return $ip.IPAddress }
    }
    return $null
}

$lan = Get-LanIPv4
if (-not $lan) {
    Write-Host 'pairing guard test skipped: no LAN address'
} else {
    Write-Host ('--- pairing connection on ' + $lan + ':47984 must NOT switch anything ---')
    $beforeMode = (Read-Status).mode
    $pairClient = $null
    try {
        $pairClient = New-Object System.Net.Sockets.TcpClient
        $pairClient.Connect($lan, 47984)
        Start-Sleep -Seconds 4
        $modeNow = (Read-Status).mode
        $inflightNow = Test-Path (Join-Path $state 'inflight.json')
        $captured = ''
        $file = Join-Path $state 'pair-client.json'
        if (Test-Path $file) {
            try { $captured = (Get-Content $file -Raw -Encoding UTF8 | ConvertFrom-Json).ip } catch { }
        }
        Write-Host ('mode after pairing request: ' + $modeNow + ' (baseline ' + $beforeMode + ')  inflight=' + $inflightNow)
        Write-Host ('pair-client.json ip: ' + $captured)
        $ok = ($modeNow -eq $beforeMode) -and (-not $inflightNow) -and ($captured -eq $lan)
        if ($ok) { Write-Host 'PAIRING-GUARD PASS' } else { Write-Host 'PAIRING-GUARD FAIL' }
    } catch {
        Write-Host ('pairing guard test error: ' + $_.Exception.Message)
    } finally {
        if ($pairClient) { $pairClient.Close() }
    }

    # Real Moonlight holds a TLS connection on RTSP 48010 for the whole session.
    # A plain TCP probe gets reset by Sunshine's RTSP server, so the port-trigger
    # path is verified with a spare port added to clientPorts for this test only.
    Write-Host '--- port-based stream trigger (spare listener) ---'
    $cfgFile = Join-Path $dev 'config.json'
    $cfgBackup = Get-Content $cfgFile -Raw -Encoding UTF8
    $listener = $null
    $pclient = $null
    try {
        $cfgObj = $cfgBackup | ConvertFrom-Json
        $cfgObj.global.watch.clientPorts = @(48010, 48999)
        $cfgObj | ConvertTo-Json -Depth 8 | Set-Content $cfgFile -Encoding UTF8
        Start-Sleep -Milliseconds 2600
        $listener = New-Object System.Net.Sockets.TcpListener([System.Net.IPAddress]::Any, 48999)
        $listener.Start()
        $pclient = New-Object System.Net.Sockets.TcpClient
        $pclient.Connect($lan, 48999)
        $t8 = Wait-Status { param($s) $s.mode -like '2670x1878*' } 20000
        Write-Host ('port-triggered switch after ' + $t8 + 'ms')
        if ($t8 -ge 0) { Write-Host 'PORT-TRIGGER PASS' } else { Write-Host 'PORT-TRIGGER FAIL' }
        try { $pclient.Close() } catch { }
        try { $listener.Stop() } catch { }
        $pclient = $null
        $listener = $null
        $t9 = Wait-Status { param($s) (-not $s.inflight) -and ($s.mode -like '3840x2160*') } 25000
        Write-Host ('port close restored after ' + $t9 + 'ms')
        if ($t9 -ge 0) { Write-Host 'PORT-RESTORE PASS' } else { Write-Host 'PORT-RESTORE FAIL' }
    } catch {
        Write-Host ('port trigger test error: ' + $_.Exception.Message)
    } finally {
        if ($pclient) { try { $pclient.Close() } catch { } }
        if ($listener) { try { $listener.Stop() } catch { } }
        Set-Content -Path $cfgFile -Value $cfgBackup -Encoding UTF8 -NoNewline
    }
}
Write-Host '--- simulate CLIENT CONNECTED ---'
Add-Content -Path $fake -Value '[2026-11-30 20:40:00.000]: Info: CLIENT CONNECTED' -Encoding UTF8
$t1 = Wait-Status { param($s) $s.mode -like '2670x1878*' }
$t2 = Wait-Status { param($s) ($s.mode -like '2670x1878*') -and ($s.textScale -eq 150) -and (-not $s.taskbarAutoHide) } 25000
Write-Host ('resolution switched after ' + $t1 + 'ms; text scale + taskbar after ' + $t2 + 'ms')
Start-Sleep -Milliseconds 1200

Write-Host '--- simulate CLIENT DISCONNECTED ---'
Add-Content -Path $fake -Value '[2026-11-30 20:40:20.000]: Info: CLIENT DISCONNECTED' -Encoding UTF8
$t3 = Wait-Status { param($s) (-not $s.inflight) -and ($s.mode -like '3840x2160*') } 30000
$t4 = Wait-Status { param($s) (-not $s.inflight) -and ($s.mode -like '3840x2160*') -and ($s.textScale -eq 100) -and $s.taskbarAutoHide } 30000
Write-Host ('mode restored after ' + $t3 + 'ms; everything back after ' + $t4 + 'ms')

Write-Host '--- engine.log tail ---'
Get-Content (Join-Path $state 'engine.log') -Tail 12

if (-not $KeepRunning) {
    Write-Host '--- stop detection must stick (pause marker + watchdog) ---'
    & powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $eng 'Gwen.Engine.ps1') -Action StopEngine | Out-Null
    Start-Sleep -Milliseconds 500
    $paused = Test-Path (Join-Path $state 'engine-paused')
    $s1 = Read-Status
    $stopped = -not (Test-Path (Join-Path $state 'watcher.pid')) -or -not (Get-Process -Id ([int](Get-Content (Join-Path $state 'watcher.pid') -Raw).Trim()) -ErrorAction SilentlyContinue)
    Write-Host ('paused marker=' + $paused + '  watcher gone=' + $stopped)
    if ($paused -and $stopped) { Write-Host 'DETECTION-STOP PASS' } else { Write-Host 'DETECTION-STOP FAIL' }

    Write-Host '--- start detection again ---'
    & powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $eng 'Gwen.Engine.ps1') -Action StartEngine | Out-Null
    $t7 = Wait-Status { param($s) $s.engineRunning } 15000
    $paused2 = Test-Path (Join-Path $state 'engine-paused')
    Write-Host ('engine back after ' + $t7 + 'ms; paused marker=' + $paused2)
    if ($t7 -ge 0 -and -not $paused2) { Write-Host 'DETECTION-START PASS' } else { Write-Host 'DETECTION-START FAIL' }
    & powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $eng 'Gwen.Engine.ps1') -Action StopEngine | Out-Null
    Write-Host 'engine stopped'
}
