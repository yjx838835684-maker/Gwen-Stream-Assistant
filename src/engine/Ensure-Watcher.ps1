# Gwen screen assistant - watchdog. Registered to run every 5 minutes; restarts the
# watcher when its heartbeat goes stale (crash, killed process, logoff race).
# ASCII only.

$ErrorActionPreference = 'Continue'
$root = $PSScriptRoot
. (Join-Path $root 'lib\config.ps1')
Initialize-GwenPaths

$age = 999
if (Test-Path $script:PausedFile) {
    Write-GwenLog 'watchdog: detection paused by user - leaving it off'
    exit 0
}
if (Test-Path $script:HeartbeatPath) {
    $age = ((Get-Date) - (Get-Item $script:HeartbeatPath).LastWriteTime).TotalSeconds
}
if ($age -lt 25) { exit 0 }

Write-GwenLog ('watchdog: heartbeat age ' + [math]::Round($age) + 's - starting watcher')
$vbs = Join-Path $root 'Start-Watcher.vbs'
if (Test-Path $vbs) {
    Start-Process -FilePath 'wscript.exe' -ArgumentList ('"' + $vbs + '"') -WindowStyle Hidden -ErrorAction SilentlyContinue | Out-Null
} else {
    Start-Process -FilePath 'powershell.exe' -ArgumentList @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-WindowStyle', 'Hidden', '-File', (Join-Path $root 'Gwen.Watcher.ps1')) -WindowStyle Hidden -ErrorAction SilentlyContinue | Out-Null
}

for ($i = 0; $i -lt 20; $i++) {
    Start-Sleep -Milliseconds 300
    if (Test-Path $script:HeartbeatPath) {
        $a2 = ((Get-Date) - (Get-Item $script:HeartbeatPath).LastWriteTime).TotalSeconds
        if ($a2 -lt 10) { Write-GwenLog 'watchdog: watcher is back'; exit 0 }
    }
}
Write-GwenLog 'watchdog: watcher did not come back'
exit 1
