# Retire the old StreamScale prototype so two engines do not fight over the same
# desktop. Safe to run when StreamScale was never installed. Must run elevated.
# ASCII only.

$ErrorActionPreference = 'Continue'
$dataRoot = 'C:\ProgramData\Gwen'
function W([string]$m) {
    Write-Host $m
    try { Add-Content -Path (Join-Path $dataRoot 'install.log') -Value ('[' + (Get-Date -Format 'yyyy-MM-dd HH:mm:ss') + '] [retire] ' + $m) -Encoding UTF8 } catch { }
}

$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'

# 1. stop the old watcher
$killed = 0
try {
    $cim = Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" -ErrorAction SilentlyContinue
    foreach ($c in $cim) {
        if ($c.CommandLine -and $c.CommandLine.Contains('StreamScale\Watcher.ps1')) {
            Stop-Process -Id $c.ProcessId -Force -ErrorAction SilentlyContinue
            $killed++
        }
    }
} catch { }
W ('stopped StreamScale watcher processes: ' + $killed)

# 2. autostart entry
try {
    if (Get-ItemProperty -Path $runKey -Name 'StreamScaleWatcher' -ErrorAction SilentlyContinue) {
        Remove-ItemProperty -Path $runKey -Name 'StreamScaleWatcher' -ErrorAction SilentlyContinue
        W 'removed StreamScaleWatcher run key'
    }
} catch { }

# 3. scheduled tasks
foreach ($t in @('StreamScaleWatchdog', 'StreamScaleBridge', 'StreamScaleBridgeKeep')) {
    & schtasks.exe /Delete /TN $t /F 2>&1 | Out-Null
    if ($LASTEXITCODE -eq 0) { W ('deleted task ' + $t) }
}

# 4. old SYSTEM bridge worker
try {
    $oldPid = 'C:\ProgramData\StreamScale\worker.pid'
    if (Test-Path $oldPid) {
        $p = 0
        try { $p = [int]((Get-Content $oldPid -Raw).Trim()) } catch { }
        if ($p -gt 0) {
            Stop-Process -Id $p -Force -ErrorAction SilentlyContinue
            W ('stopped old bridge worker pid ' + $p)
        }
    }
} catch { }

W 'retire step done'
