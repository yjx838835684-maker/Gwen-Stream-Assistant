# Post-install verification for Gwen. Read-only checks; prints PASS/FAIL lines.
$ErrorActionPreference = 'Continue'
$fail = 0
function Check([string]$name, [bool]$ok, [string]$detail) {
    $tag = if ($ok) { 'PASS' } else { 'FAIL'; }
    Write-Host ('[' + $tag + '] ' + $name + $(if ($detail) { '  ' + $detail } else { '' }))
    if (-not $ok) { $script:fail++ }
}

$target = 'C:\Program Files\Gwen'
$data = 'C:\ProgramData\Gwen'
$exe = Join-Path $target 'Gwen的串流助手.exe'
$engine = Join-Path $target 'engine\Gwen.Engine.ps1'

Check 'program dir' (Test-Path $target) $target
Check 'ui exe' (Test-Path $exe) $exe
Check 'engine script' (Test-Path $engine) $engine
Check 'config.json' (Test-Path (Join-Path $data 'config.json')) (Join-Path $data 'config.json')
foreach ($dll in @('Microsoft.Web.WebView2.Core.dll', 'Microsoft.Web.WebView2.Wpf.dll', 'WebView2Loader.dll')) {
    Check ('webview2 ' + $dll) (Test-Path (Join-Path $target $dll)) ''
}
Check 'icon asset' (Test-Path (Join-Path $target 'assets\gwen.ico')) ''

foreach ($t in @('GwenWatchdog', 'GwenStartWatcher', 'GwenBridge', 'GwenBridgeKeep')) {
    $q = (& schtasks.exe /Query /TN $t 2>&1) -join ' '
    $denied = ($q -match 'Access is denied' -or $q -match '拒绝访问')
    # SYSTEM tasks created by an elevated install carry an admin-only ACL, so a
    # normal user gets "access denied" - that still proves the task exists.
    Check ('task ' + $t) ($LASTEXITCODE -eq 0 -or $denied) $(if ($denied) { '(admin-only ACL)' } else { '' })
}

$run = Get-ItemProperty -Path 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' -Name 'GwenEngine' -ErrorAction SilentlyContinue
Check 'run key' ($null -ne $run) $(if ($run) { $run.GwenEngine } else { '' })

$hb = Join-Path $data 'state\heartbeat.txt'
$hbOk = $false
if (Test-Path $hb) { $hbOk = (((Get-Date) - (Get-Item $hb).LastWriteTime).TotalSeconds -lt 30) }
Check 'watcher heartbeat' $hbOk ''

$bridgeAlive = Join-Path $data 'bridge\worker.alive'
$bOk = $false
if (Test-Path $bridgeAlive) { $bOk = (((Get-Date) - (Get-Item $bridgeAlive).LastWriteTime).TotalSeconds -lt 30) }
Check 'system bridge worker' $bOk ''

$pausedFile = Join-Path $data 'state\engine-paused'
Check 'detection not paused' (-not (Test-Path $pausedFile)) $(if (Test-Path $pausedFile) { 'engine-paused exists (user pressed stop)' } else { '' })

if (Test-Path $engine) {
    $detect = (& powershell.exe -NoProfile -ExecutionPolicy Bypass -File $engine -Action DetectClient -Json) -join ''
    $detectOk = $false
    try { $det = $detect | ConvertFrom-Json; $detectOk = ($null -ne $det) } catch { }
    Check 'engine DetectClient -Json' $detectOk $detect.Trim()
}
if (Test-Path $engine) {
    $json = (& powershell.exe -NoProfile -ExecutionPolicy Bypass -File $engine -Action Status -Json) -join ''
    $parsed = $null
    try { $parsed = $json | ConvertFrom-Json } catch { }
    Check 'engine Status -Json' ($null -ne $parsed) $(if ($parsed) { $parsed.mode } else { $json })
}

if (Test-Path $exe) {
    $p = Start-Process -FilePath $exe -ArgumentList '--selftest' -PassThru -WindowStyle Normal
    $exited = $p.WaitForExit(15000)
    $code = if ($exited) { $p.ExitCode } else { -999 }
    if (-not $exited) { Stop-Process -Id $p.Id -Force -ErrorAction SilentlyContinue }
    Check 'ui --selftest' ($exited -and $code -eq 0) ('exit=' + $code)
}

Write-Host ''
Write-Host ('failures: ' + $fail)
if ($fail -gt 0) { exit 1 } else { exit 0 }
