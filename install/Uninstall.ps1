# Gwen uninstall. Must run elevated.
# Removes tasks, autostart, shortcuts and program files. Keeps user data unless -Purge.

param([switch]$Purge)

$ErrorActionPreference = 'Continue'
$target = 'C:\Program Files\Gwen'
$dataRoot = 'C:\ProgramData\Gwen'
$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'

$id = [Security.Principal.WindowsIdentity]::GetCurrent()
$isAdmin = (New-Object Security.Principal.WindowsPrincipal($id)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Write-Host '需要管理员权限。请右键「卸载.cmd」→ 以管理员身份运行。' -ForegroundColor Red
    exit 1
}

function W([string]$m) { Write-Host $m; try { Add-Content -Path (Join-Path $dataRoot 'install.log') -Value ('[' + (Get-Date -Format 'yyyy-MM-dd HH:mm:ss') + '] ' + $m) -Encoding UTF8 } catch { } }

W '=== uninstall ==='

# stop processes
try {
    $pidFile = Join-Path $dataRoot 'state\watcher.pid'
    if (Test-Path $pidFile) {
        $wpid = 0
        try { $wpid = [int]((Get-Content $pidFile -Raw).Trim()) } catch { }
        if ($wpid -gt 0) { Stop-Process -Id $wpid -Force -ErrorAction SilentlyContinue }
    }
    Get-Process -Name 'Gwen的串流助手' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
    $spawnPid = Join-Path $dataRoot 'bridge\worker.pid'
    if (Test-Path $spawnPid) {
        $bpid = 0
        try { $bpid = [int]((Get-Content $spawnPid -Raw).Trim()) } catch { }
        if ($bpid -gt 0) { Stop-Process -Id $bpid -Force -ErrorAction SilentlyContinue }
    }
} catch { }

# tasks
foreach ($t in @('GwenWatchdog', 'GwenStartWatcher', 'GwenBridge', 'GwenBridgeKeep', 'GwenStartSunshine', 'GwenRestartSunshine')) {
    & schtasks.exe /Delete /TN $t /F 2>&1 | Out-Null
    W ('deleted task ' + $t + ' exit=' + $LASTEXITCODE)
}

# autostart
try {
    Remove-ItemProperty -Path $runKey -Name 'GwenEngine' -ErrorAction SilentlyContinue
    W 'Run key removed'
} catch { }

# shortcuts
try {
    $startMenu = Join-Path $env:ProgramData 'Microsoft\Windows\Start Menu\Programs\Gwen的串流助手.lnk'
    Remove-Item -Path (Join-Path $env:ProgramData 'Microsoft\Windows\Start Menu\Programs\Gwen的画面助手.lnk') -Force -ErrorAction SilentlyContinue
    Remove-Item -Path (Join-Path ([Environment]::GetFolderPath('CommonDesktopDirectory')) 'Gwen的画面助手.lnk') -Force -ErrorAction SilentlyContinue
    Remove-Item -Path $startMenu -Force -ErrorAction SilentlyContinue
    $desktop = [Environment]::GetFolderPath('CommonDesktopDirectory')
    Remove-Item -Path (Join-Path $desktop 'Gwen的串流助手.lnk') -Force -ErrorAction SilentlyContinue
    W 'shortcuts removed'
} catch { }

# program files
try {
    Remove-Item -Path $target -Recurse -Force -ErrorAction SilentlyContinue
    W 'program files removed'
} catch { W ('remove failed: ' + $_.Exception.Message) }

if ($Purge) {
    try {
        Remove-Item -Path $dataRoot -Recurse -Force -ErrorAction SilentlyContinue
        W 'data removed'
    } catch { }
} else {
    W ('kept data in ' + $dataRoot)
}

Write-Host '卸载完成。' -ForegroundColor Green
