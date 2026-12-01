@echo off
rem Gwen screen assistant - uninstaller launcher (pure ASCII, see 安装.cmd).
setlocal
if /i "%~1"=="--elevated" goto run
net session >nul 2>&1
if not errorlevel 1 goto run
powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "Start-Process -FilePath '%~f0' -ArgumentList '--elevated' -Verb RunAs"
exit /b
:run
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0install\Uninstall.ps1"
echo.
pause
