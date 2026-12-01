# Build the Gwen WPF UI into a single exe (plus the WebView2 wrapper DLLs).
# csc.exe from the .NET Framework 4.8 folder is used on purpose: no SDK needed.
param([switch]$Quiet)

$ErrorActionPreference = 'Stop'
$root  = Split-Path -Parent $PSScriptRoot
$src   = Join-Path $root 'src\ui\GwenApp.cs'
$icon  = Join-Path $root 'assets\gwen.ico'
$outDir = Join-Path $root 'build\out'
$asciiExe = Join-Path $outDir 'GwenApp.exe'
$exe   = Join-Path $outDir 'Gwen的串流助手.exe'
$wv2   = Join-Path $root 'lib\webview2'

$cscCandidates = @(
    'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe',
    'C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe'
)
$csc = $cscCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $csc) { throw 'csc.exe not found' }
$wpfDir = Join-Path (Split-Path -Parent $csc) 'WPF'
if (-not (Test-Path (Join-Path $wpfDir 'PresentationFramework.dll'))) { throw "WPF assemblies not found at $wpfDir" }
if (-not (Test-Path (Join-Path $wv2 'Microsoft.Web.WebView2.Wpf.dll'))) { throw "WebView2 SDK missing at $wv2" }
if (-not (Test-Path $src)) { throw "UI source missing: $src" }
New-Item -ItemType Directory -Force -Path $outDir | Out-Null

# csc mangles non-ASCII /out: paths, so compile to an ASCII name and rename after.
$argsList = @(
    '/nologo', '/target:winexe', '/platform:anycpu', '/optimize+', '/warn:4',
    ("/out:$asciiExe"),
    ("/win32icon:$icon"),
    '/r:System.dll', '/r:System.Core.dll', '/r:System.Xaml.dll', '/r:System.Drawing.dll',
    '/r:System.Windows.Forms.dll', '/r:System.Security.dll', '/r:System.ServiceProcess.dll',
    ("/r:" + (Join-Path $wpfDir 'PresentationFramework.dll')),
    ("/r:" + (Join-Path $wpfDir 'PresentationCore.dll')),
    ("/r:" + (Join-Path $wpfDir 'WindowsBase.dll')),
    ("/r:" + (Join-Path $wv2 'Microsoft.Web.WebView2.Core.dll')),
    ("/r:" + (Join-Path $wv2 'Microsoft.Web.WebView2.Wpf.dll')),
    $src
)

$output = & $csc @argsList 2>&1
$code = $LASTEXITCODE
if (-not $Quiet -or $code -ne 0) { $output | ForEach-Object { Write-Host $_ } }
if ($code -ne 0) { throw "csc failed with exit code $code" }

# a previous build may still be running (or held by Explorer); stop it first
Get-Process -Name 'Gwen的串流助手' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 250
if (Test-Path $exe) { Remove-Item $exe -Force -ErrorAction SilentlyContinue }
if (Test-Path $exe) { throw "cannot overwrite $exe - still in use" }
Move-Item -Path $asciiExe -Destination $exe -Force

# the WebView2 wrapper assemblies + native loader must sit next to the exe
foreach ($dll in @('Microsoft.Web.WebView2.Core.dll', 'Microsoft.Web.WebView2.Wpf.dll', 'WebView2Loader.dll')) {
    Copy-Item -Path (Join-Path $wv2 $dll) -Destination $outDir -Force
}

Write-Host ("built: " + $exe + "  (" + [math]::Round((Get-Item $exe).Length / 1kb) + " KB)")
exit 0
