# Gwen install / repair.
# Two modes:
#   -UserScope   : no admin needed. Installs under %LOCALAPPDATA%\Programs\Gwen,
#                  registers a per-user autostart + watchdog, no SYSTEM bridge.
#   (default)    : elevated install into Program Files, full feature set.
# Emits machine-readable progress lines: "STEP=<key>" and finally "GWEN_EXIT=<code>".
param(
    [string]$TargetDir = '',
    [switch]$UserScope,
    [switch]$ElevatedExtras
)

$ErrorActionPreference = 'Continue'
$here = $PSScriptRoot
$srcRoot = Split-Path -Parent $here
$dataRoot = 'C:\ProgramData\Gwen'
$logPath = Join-Path $dataRoot 'install.log'
$appExe = 'Gwen的串流助手.exe'
$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'

function Step([string]$key) { Write-Host ("STEP=" + $key); Write-Host ("  -> " + $key) }
function W([string]$m) {
    Write-Host $m
    try { Add-Content -Path $logPath -Value ('[' + (Get-Date -Format 'yyyy-MM-dd HH:mm:ss') + '] ' + $m) -Encoding UTF8 } catch { }
}
function Test-Admin {
    $id = [Security.Principal.WindowsIdentity]::GetCurrent()
    return (New-Object Security.Principal.WindowsPrincipal($id)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

if (-not $TargetDir) {
    if ($UserScope) { $TargetDir = Join-Path $env:LOCALAPPDATA 'Programs\Gwen' }
    else { $TargetDir = 'C:\Program Files\Gwen' }
}
$target = $TargetDir
$isAdmin = Test-Admin

New-Item -ItemType Directory -Force -Path $dataRoot | Out-Null
W ('=== install ' + (Get-Date -Format 'yyyy-MM-dd HH:mm:ss') + '  target=' + $target + '  userScope=' + [bool]$UserScope + '  admin=' + $isAdmin)

if (-not $UserScope -and -not $isAdmin) {
    W 'ERROR: 需要管理员权限（或使用 -UserScope 安装到用户目录）'
    Write-Host 'GWEN_EXIT=1'
    exit 1
}

# 0. retire the old StreamScale prototype (only when elevated)
if ($isAdmin) {
    Step 'retire'
    $retire = Join-Path $here 'Retire-StreamScale.ps1'
    if (Test-Path $retire) {
        try { & powershell.exe -NoProfile -ExecutionPolicy Bypass -File $retire | Out-Null } catch { }
    }
}

# 1. stop running pieces
Step 'stop'
try {
    $pidFile = Join-Path $dataRoot 'state\watcher.pid'
    if (Test-Path $pidFile) {
        $wpid = 0
        try { $wpid = [int]((Get-Content $pidFile -Raw).Trim()) } catch { }
        if ($wpid -gt 0) { Stop-Process -Id $wpid -Force -ErrorAction SilentlyContinue }
    }
    Get-Process -Name 'Gwen的串流助手' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
    # a fresh install means "detection on": drop pause/stop markers from an older run
    Remove-Item -Path (Join-Path $dataRoot 'state\engine-paused') -Force -ErrorAction SilentlyContinue
    Remove-Item -Path (Join-Path $dataRoot 'state\engine-stop-request') -Force -ErrorAction SilentlyContinue
} catch { }
Start-Sleep -Milliseconds 400

# 2. copy program files
Step 'copy'
New-Item -ItemType Directory -Force -Path $target | Out-Null
# 用户可能直接把压缩包解压到安装目录（target 就是安装包所在目录）：
# 这时不能从自己复制到自己，否则 Copy-Item 会报“无法使用项其自身覆盖该项”。
$sameDir = $false
try {
    $targetFull = [System.IO.Path]::GetFullPath($target).TrimEnd('\')
    $srcFull = [System.IO.Path]::GetFullPath($srcRoot).TrimEnd('\')
    $sameDir = [string]::Equals($targetFull, $srcFull, [StringComparison]::OrdinalIgnoreCase)
} catch { }
$copyErrors = 0
if ($sameDir) {
    W 'source == target (installing in the unzipped folder): skip copying program files'
} else {
    foreach ($item in @($appExe, 'engine', 'assets', 'docs', 'install')) {
        $from = Join-Path $srcRoot $item
        if (-not (Test-Path $from)) { continue }
        try { Copy-Item -Path $from -Destination $target -Recurse -Force -ErrorAction Stop }
        catch { $copyErrors++; W ('copy failed: ' + $item + ' -> ' + $_.Exception.Message) }
    }
    try {
        Get-ChildItem -Path $srcRoot -Filter '*.dll' -ErrorAction SilentlyContinue | ForEach-Object {
            Copy-Item -Path $_.FullName -Destination $target -Force -ErrorAction Stop
        }
    } catch { W ('dll copy failed: ' + $_.Exception.Message) }
}
try {
    Get-ChildItem -Path $srcRoot -Recurse -File -ErrorAction SilentlyContinue | Unblock-File -ErrorAction SilentlyContinue
    Get-ChildItem -Path $target -Recurse -File -ErrorAction SilentlyContinue | Unblock-File -ErrorAction SilentlyContinue
} catch { }
W ('copied to ' + $target + ' (errors=' + $copyErrors + ')')

# 3. data dir + default config
Step 'config'
if ($isAdmin) { & icacls.exe $dataRoot /grant '*S-1-5-32-545:(OI)(CI)M' /T /C 2>&1 | Out-Null }
$cfgPath = Join-Path $dataRoot 'config.json'
if (-not (Test-Path $cfgPath)) {
    $def = Join-Path $target 'engine\config.default.json'
    if (Test-Path $def) { Copy-Item $def $cfgPath -Force; W 'default config written' }
}

# 4. autostart + watchdog
Step 'autostart'
try {
    Set-ItemProperty -Path $runKey -Name 'GwenEngine' -Value ('wscript.exe "' + (Join-Path $target 'engine\Start-Watcher.vbs') + '"') -Force
    W 'Run key registered'
} catch { W ('Run key failed: ' + $_.Exception.Message) }

$watchVbs = Join-Path $target 'engine\Start-Watchdog.vbs'
if ($UserScope) {
    # registering a scheduled task needs elevation on most systems; the Run key
    # above already restarts the engine at logon, so skip it silently here.
    W 'watchdog task skipped (user scope)'
} else {
try {
    $watchAction = New-ScheduledTaskAction -Execute 'wscript.exe' -Argument ('"' + $watchVbs + '"')
    $watchTrigger = New-ScheduledTaskTrigger -Once -At (Get-Date).AddMinutes(1) -RepetitionInterval (New-TimeSpan -Minutes 5)
    # RunLevel Limited: the watchdog must never spawn an elevated watcher, or the
    # app could not stop detection later without another UAC prompt.
    $watchPrincipal = New-ScheduledTaskPrincipal -UserId ($env:USERDOMAIN + '\' + $env:USERNAME) -LogonType Interactive -RunLevel Limited
    Register-ScheduledTask -TaskName 'GwenWatchdog' -Action $watchAction -Trigger $watchTrigger -Principal $watchPrincipal -Description 'Gwen engine watchdog' -Force | Out-Null
    W 'GwenWatchdog registered'
} catch { W ('watchdog register failed: ' + $_.Exception.Message) }
}

# 5. shortcuts (user scope = per-user locations)
Step 'shortcut'
try {
    $sh = New-Object -ComObject WScript.Shell
    $userPrograms = Join-Path $env:APPDATA 'Microsoft\Windows\Start Menu\Programs'
    $lnk1 = $sh.CreateShortcut((Join-Path $userPrograms 'Gwen的串流助手.lnk'))
    $lnk1.TargetPath = Join-Path $target $appExe
    $lnk1.WorkingDirectory = $target
    $lnk1.IconLocation = (Join-Path $target 'assets\gwen.ico')
    $lnk1.Description = 'Gwen的串流助手'
    $lnk1.Save()
    $desktop = [Environment]::GetFolderPath('Desktop')
    $lnk2 = $sh.CreateShortcut((Join-Path $desktop 'Gwen的串流助手.lnk'))
    $lnk2.TargetPath = Join-Path $target $appExe
    $lnk2.WorkingDirectory = $target
    $lnk2.IconLocation = (Join-Path $target 'assets\gwen.ico')
    $lnk2.Save()
    W 'shortcuts created'
} catch { W ('shortcut failed: ' + $_.Exception.Message) }

# 5b. AUMID 快捷方式：Windows 只给注册了 AUMID 的开始菜单快捷方式弹通知气泡
try {
    $toastFix = Join-Path $target 'engine\Fix-ToastShortcut.ps1'
    $installedExe = Join-Path $target $appExe
    if ((Test-Path $toastFix) -and (Test-Path $installedExe)) {
        & powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File $toastFix -ExePath $installedExe | Out-Null
        W 'toast (AUMID) shortcut registered'
    }
} catch { W ('toast shortcut failed: ' + $_.Exception.Message) }

# 6. admin-only extras
if ($isAdmin) {
    Step 'sunshine'
    function Test-SunshineInstalled {
        foreach ($p in @(
                (Join-Path $env:ProgramFiles 'Sunshine\sunshine.exe'),
                (Join-Path ${env:ProgramFiles(x86)} 'Sunshine\sunshine.exe')
            )) {
            if ($p -and (Test-Path $p)) { return $true }
        }
        foreach ($k in @(
                'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\*',
                'HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\*'
            )) {
            try {
                $hit = Get-ItemProperty $k -ErrorAction SilentlyContinue | Where-Object { $_.DisplayName -like 'Sunshine*' }
                if ($hit) { return $true }
            } catch { }
        }
        return $false
    }

    if (Test-SunshineInstalled) {
        W 'Sunshine already installed - skipping bundled installer'
    } else {
        $msi = Get-ChildItem (Join-Path $srcRoot 'vendor\Sunshine-Windows-*-installer.msi') -ErrorAction SilentlyContinue | Select-Object -First 1
        if ($null -eq $msi) {
            W 'Sunshine is missing and the package has no bundled installer'
        } else {
            W ('installing bundled Sunshine: ' + $msi.Name)
            $msiLog = Join-Path $dataRoot 'sunshine-msi.log'
            $mp = Start-Process -FilePath 'msiexec.exe' -ArgumentList @('/i', ('"' + $msi.FullName + '"'), '/qn', '/norestart', '/l*v', ('"' + $msiLog + '"')) -Wait -PassThru
            W ('msiexec exit=' + $mp.ExitCode)
            Start-Sleep -Milliseconds 1500
            # A freshly installed Sunshine gets a certificate that only starts being
            # valid "now". Phones whose clock lags would reject it during pairing,
            # so back-date the certificate while nothing is paired yet.
            $fix = Join-Path $here 'Fix-Pairing-Cert.ps1'
            if (Test-Path $fix) {
                try {
                    & powershell.exe -NoProfile -ExecutionPolicy Bypass -File $fix | Out-Null
                    W 'backdated the new Sunshine certificate'
                } catch { W ('certificate backdate failed: ' + $_.Exception.Message) }
            }
        }
    }

    # ---- 只保留串流助手一个托盘图标 + 内置后台默认中文 --------------------
    # Sunshine 自己也会在任务栏放一个托盘图标、并且弹英文提醒；关掉它的
    # system_tray 后由串流助手统一发中文通知。locale=zh 让内置后台默认中文。
    $sunConfDir = Join-Path $env:ProgramFiles 'Sunshine\config'
    $sunConf = Join-Path $sunConfDir 'sunshine.conf'
    try {
        New-Item -ItemType Directory -Force -Path $sunConfDir | Out-Null
        $lines = @()
        if (Test-Path $sunConf) { $lines = @(Get-Content -Path $sunConf -ErrorAction SilentlyContinue) }
        $kept = @()
        foreach ($line in $lines) {
            if ($line -match '^\s*locale\s*=') { continue }
            if ($line -match '^\s*system_tray\s*=') { continue }
            $kept += $line
        }
        $kept += 'locale = zh'
        $kept += 'system_tray = disabled'
        [System.IO.File]::WriteAllLines($sunConf, [string[]]$kept, (New-Object System.Text.UTF8Encoding($false)))
        W 'sunshine.conf -> locale=zh, system_tray=disabled'
    } catch { W ('sunshine.conf update failed: ' + $_.Exception.Message) }

    $svc = Get-Service -Name 'sunshineservice' -ErrorAction SilentlyContinue
    if ($svc) {
        try { Set-Service -Name 'sunshineservice' -StartupType Automatic -ErrorAction SilentlyContinue } catch { }
        # 重启一次让新的 sunshine.conf 生效（已在运行的实例不会热加载这两项）
        try {
            if ($svc.Status -eq 'Running') { Restart-Service -Name 'sunshineservice' -Force -ErrorAction SilentlyContinue }
            else { Start-Service -Name 'sunshineservice' -ErrorAction SilentlyContinue }
        } catch { W ('sunshine service start/restart failed: ' + $_.Exception.Message) }
        Start-Sleep -Milliseconds 800
        $svc = Get-Service -Name 'sunshineservice' -ErrorAction SilentlyContinue
        W ('sunshine service: ' + $svc.Status)

        # 等网页接口真正可用再结束安装：这样第一次打开软件时控制台是秒开的。
        $curlExe = Join-Path $env:SystemRoot 'System32\curl.exe'
        $sw = [Diagnostics.Stopwatch]::StartNew()
        $webReady = $false
        for ($i = 0; $i -lt 100; $i++) {
            if (Test-Path $curlExe) {
                $code = & $curlExe -sk -m 3 -o NUL -w '%{http_code}' 'https://localhost:47990/api/configLocale' 2>$null
                if ($code -eq '200') { $webReady = $true; break }
            } else {
                try {
                    $client = New-Object System.Net.Sockets.TcpClient
                    $ar = $client.BeginConnect('127.0.0.1', 47990, $null, $null)
                    if ($ar.AsyncWaitHandle.WaitOne(1000)) { $client.EndConnect($ar); $client.Close(); $webReady = $true; break }
                    $client.Close()
                } catch { }
            }
            Start-Sleep -Milliseconds 600
        }
        W ('sunshine web ready=' + $webReady + ' after ' + [int]$sw.ElapsedMilliseconds + 'ms')
    }

    Step 'tasks'
    $spawnScript = Join-Path $target 'engine\Spawn-Bridge.ps1'
    $spawnAction = New-ScheduledTaskAction -Execute 'powershell.exe' -Argument ('-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File "' + $spawnScript + '"')
    $sysPrincipal = New-ScheduledTaskPrincipal -UserId 'SYSTEM' -LogonType ServiceAccount -RunLevel Highest
    try {
        Register-ScheduledTask -TaskName 'GwenBridge' -Action $spawnAction -Trigger (New-ScheduledTaskTrigger -AtStartup) -Principal $sysPrincipal -Description 'Gwen SYSTEM display bridge (boot)' -Force | Out-Null
        Register-ScheduledTask -TaskName 'GwenBridgeKeep' -Action $spawnAction -Trigger (New-ScheduledTaskTrigger -Once -At (Get-Date).AddMinutes(2) -RepetitionInterval (New-TimeSpan -Minutes 5)) -Principal $sysPrincipal -Description 'Gwen SYSTEM display bridge (keepalive)' -Force | Out-Null
        Start-ScheduledTask -TaskName 'GwenBridge'
        W 'bridge tasks registered'
    } catch { W ('bridge register failed: ' + $_.Exception.Message) }

    foreach ($pair in @(
            @{ name = 'GwenStartSunshine'; cmd = 'Start-Service sunshineservice' },
            @{ name = 'GwenRestartSunshine'; cmd = 'Restart-Service sunshineservice -Force' }
        )) {
        try {
            $a = New-ScheduledTaskAction -Execute 'powershell.exe' -Argument ('-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -Command "' + $pair.cmd + '"')
            $p2 = New-ScheduledTaskPrincipal -UserId ($env:USERDOMAIN + '\' + $env:USERNAME) -LogonType Interactive -RunLevel Highest
            Register-ScheduledTask -TaskName $pair.name -Action $a -Principal $p2 -Description 'Gwen helper' -Force | Out-Null
            W ($pair.name + ' registered')
        } catch { W ($pair.name + ' register failed: ' + $_.Exception.Message) }
    }
} else {
    W 'user-scope install: SYSTEM bridge, Sunshine MSI and service tasks are left out (run the setup as administrator to enable them)'
}

# 7. start the engine as the logged-in user (never elevated: an elevated watcher
#    could not be stopped from the app without another UAC prompt)
Step 'start'
try {
    $watcherVbs = Join-Path $target 'engine\Start-Watcher.vbs'
    $started = $false
    if ($isAdmin) {
        try {
            $startAction = New-ScheduledTaskAction -Execute 'wscript.exe' -Argument ('"' + $watcherVbs + '"')
            $startPrincipal = New-ScheduledTaskPrincipal -UserId ($env:USERDOMAIN + '\' + $env:USERNAME) -LogonType Interactive -RunLevel Limited
            Register-ScheduledTask -TaskName 'GwenStartWatcher' -Action $startAction -Principal $startPrincipal -Description 'Gwen engine start (user level)' -Force | Out-Null
            Start-ScheduledTask -TaskName 'GwenStartWatcher'
            $started = $true
            W 'engine start task launched (user level)'
        } catch { W ('engine start task failed: ' + $_.Exception.Message) }
    }
    if (-not $started) {
        Start-Process -FilePath 'wscript.exe' -ArgumentList ('"' + $watcherVbs + '"') -WindowStyle Hidden
        W 'engine started from this process'
    }
    Start-Sleep -Milliseconds 2500
    $hb = Join-Path $dataRoot 'state\heartbeat.txt'
    W ('engine started: ' + (Test-Path $hb))
} catch { W ('engine start failed: ' + $_.Exception.Message) }

Step 'done'
W 'install done'
Write-Host 'GWEN_EXIT=0'
exit 0
