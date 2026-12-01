@echo off
rem Gwen screen assistant - installer entry point.
rem Prefers the graphical setup (GwenSetup.exe); falls back to the scripted
rem installer when the setup binary is missing. Pure ASCII on purpose.
setlocal
if exist "%~dp0GwenSetup.exe" goto setup
net session >nul 2>&1
if not errorlevel 1 goto script
powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "Start-Process -FilePath '%~f0' -ArgumentList '--elevated' -Verb RunAs"
exit /b
:script
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0install\Install.ps1"
echo.
pause
exit /b
:setup
start "" "%~dp0GwenSetup.exe"
exit /b
