# Launch the built UI, capture its window to a PNG, then close it.
# Used to check the visual result without a human in the loop. ASCII only.
param(
    [string]$Exe = 'G:\DeepssekWork\Gwen\build\out\Gwen的串流助手.exe',
    [string]$Out = 'G:\DeepssekWork\Gwen\build\ui-check.png',
    [int]$WaitSeconds = 5,
    [switch]$KeepOpen
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public static class WinShot
{
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int Left, Top, Right, Bottom; }
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int cmd);
}
'@

if (-not (Test-Path $Exe)) { throw "exe not found: $Exe" }
Get-Process -Name 'Gwen的串流助手' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 400

$p = Start-Process -FilePath $Exe -PassThru
Start-Sleep -Seconds $WaitSeconds
$p.Refresh()
if ($p.HasExited) { throw ("app exited early, code=" + $p.ExitCode) }
$h = $p.MainWindowHandle
if ($h -eq [IntPtr]::Zero) { throw 'no main window handle' }
[void][WinShot]::ShowWindow($h, 5)
[void][WinShot]::SetForegroundWindow($h)
Start-Sleep -Milliseconds 700

$r = New-Object WinShot+RECT
[void][WinShot]::GetWindowRect($h, [ref]$r)
$w = $r.Right - $r.Left
$hh = $r.Bottom - $r.Top
$bmp = New-Object System.Drawing.Bitmap($w, $hh)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.CopyFromScreen($r.Left, $r.Top, 0, 0, (New-Object System.Drawing.Size($w, $hh)))
$g.Dispose()
$bmp.Save($Out, [System.Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()
Write-Output ('captured ' + $w + 'x' + $hh + ' -> ' + $Out)

if (-not $KeepOpen) {
    Stop-Process -Id $p.Id -Force -ErrorAction SilentlyContinue
    Write-Output 'app closed'
} else {
    Write-Output ('left running pid=' + $p.Id)
}
