# Build the Gwen setup wizard exe.
param([switch]$Quiet)

$ErrorActionPreference = 'Stop'
$root  = Split-Path -Parent $PSScriptRoot
$src   = Join-Path $root 'src\setup\GwenSetup.cs'
$icon  = Join-Path $root 'assets\gwen.ico'
$outDir = Join-Path $root 'build\out'
$asciiExe = Join-Path $outDir 'GwenSetup.raw.exe'
$exe   = Join-Path $outDir 'GwenSetup.exe'

$cscCandidates = @(
    'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe',
    'C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe'
)
$csc = $cscCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $csc) { throw 'csc.exe not found' }
$wpfDir = Join-Path (Split-Path -Parent $csc) 'WPF'
if (-not (Test-Path (Join-Path $wpfDir 'PresentationFramework.dll'))) { throw "WPF assemblies not found at $wpfDir" }
if (-not (Test-Path $src)) { throw "setup source missing: $src" }
New-Item -ItemType Directory -Force -Path $outDir | Out-Null

$argsList = @(
    '/nologo', '/target:winexe', '/platform:anycpu', '/optimize+', '/warn:4',
    ("/out:$asciiExe"),
    ("/win32icon:$icon"),
    '/r:System.dll', '/r:System.Core.dll', '/r:System.Xaml.dll', '/r:System.Drawing.dll',
    '/r:System.Windows.Forms.dll',
    ("/r:" + (Join-Path $wpfDir 'PresentationFramework.dll')),
    ("/r:" + (Join-Path $wpfDir 'PresentationCore.dll')),
    ("/r:" + (Join-Path $wpfDir 'WindowsBase.dll')),
    $src
)

$output = & $csc @argsList 2>&1
$code = $LASTEXITCODE
if (-not $Quiet -or $code -ne 0) { $output | ForEach-Object { Write-Host $_ } }
if ($code -ne 0) { throw "csc failed with exit code $code" }

Get-Process -Name 'GwenSetup' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 250
if (Test-Path $exe) { Remove-Item $exe -Force -ErrorAction SilentlyContinue }
if (Test-Path $exe) { throw "cannot overwrite $exe - still in use" }
Move-Item -Path $asciiExe -Destination $exe -Force

Write-Host ("built: " + $exe + "  (" + [math]::Round((Get-Item $exe).Length / 1kb) + " KB)")
exit 0
