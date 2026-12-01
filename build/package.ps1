# Assemble a distributable folder + zip for Gwen 画面助手.
param([string]$Version = '1.0.0')

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$dist = Join-Path $root 'dist'
$stageName = 'Gwen-Assistant-' + $Version   # ASCII on purpose: a Chinese folder name breaks cmd on non-Chinese Windows
$stage = Join-Path $dist $stageName
$zip = Join-Path $dist ($stageName + '.zip')

Write-Host '== building UI =='
& (Join-Path $PSScriptRoot 'build-ui.ps1') | Out-Host

$exe = Join-Path $PSScriptRoot 'out\Gwen的串流助手.exe'
if (-not (Test-Path $exe)) { throw 'UI exe missing' }

Write-Host '== staging =='
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Force -Path $stage | Out-Null

Copy-Item $exe $stage -Force
# graphical setup (optional): shipped at the package root so 安装.cmd can launch it
$setupExe = Join-Path $PSScriptRoot 'out\GwenSetup.exe'
if (Test-Path $setupExe) {
    Copy-Item $setupExe $stage -Force
    Write-Host 'included GwenSetup.exe'
} else {
    Write-Host 'WARNING: GwenSetup.exe not built - package will fall back to the scripted installer'
}
# WebView2 wrapper + native loader must sit next to the exe
foreach ($dll in @('Microsoft.Web.WebView2.Core.dll', 'Microsoft.Web.WebView2.Wpf.dll', 'WebView2Loader.dll')) {
    $dllPath = Join-Path $root ('lib\webview2\' + $dll)
    if (Test-Path $dllPath) { Copy-Item $dllPath $stage -Force }
}
foreach ($d in @('engine', 'assets', 'install', 'docs', 'vendor')) {
    $src = Join-Path $root ('src\' + $d)
    if ($d -eq 'engine') { $src = Join-Path $root 'src\engine' }
    if ($d -eq 'assets') { $src = Join-Path $root 'assets' }
    if ($d -eq 'install') { $src = Join-Path $root 'install' }
    if ($d -eq 'docs') { $src = Join-Path $root 'docs' }
    if ($d -eq 'vendor') { $src = Join-Path $root 'vendor' }
    if (Test-Path $src) { Copy-Item $src (Join-Path $stage $d) -Recurse -Force }
}

# keep the contract doc out of the shipped build, keep the user guide in
Remove-Item (Join-Path $stage 'docs\CONTRACT.md') -Force -ErrorAction SilentlyContinue
$guide = Join-Path $root 'docs\使用说明.txt'
if (Test-Path $guide) { Copy-Item $guide $stage -Force }

foreach ($cmd in @('安装.cmd', '卸载.cmd', '修复配对证书.cmd', 'Fix-Pairing.cmd')) {
    Copy-Item (Join-Path $root ('install\' + $cmd)) $stage -Force
}

# drop dev-only leftovers from the engine payload
Get-ChildItem (Join-Path $stage 'engine') -Recurse -Include '*.log', '*.pid', '*.json.tmp' -ErrorAction SilentlyContinue |
    Remove-Item -Force -ErrorAction SilentlyContinue

Write-Host '== zipping =='
if (Test-Path $zip) { Remove-Item $zip -Force }
Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $zip -CompressionLevel Optimal

$sizeMb = [math]::Round((Get-Item $zip).Length / 1MB, 2)
Write-Host ''
Write-Host ('folder : ' + $stage)
Write-Host ('zip    : ' + $zip + '  (' + $sizeMb + ' MB)')
