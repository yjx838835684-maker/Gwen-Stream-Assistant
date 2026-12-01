@echo off
rem Repairs Sunshine pairing when the client reports
rem "Certificate verification failed" (usually a clock skew between the phone
rem and the PC). Regenerates the host certificate back-dated to 2020.
rem Pure ASCII on purpose.
setlocal
if /i "%~1"=="--elevated" goto run
net session >nul 2>&1
if not errorlevel 1 goto run
powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "Start-Process -FilePath '%~f0' -ArgumentList '--elevated' -Verb RunAs"
exit /b
:run
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0install\Fix-Pairing-Cert.ps1"
echo.
echo 完成。请到手机上把本机（Bedeva）从 Moonlight 里删除，再重新添加、重新配对。
echo.
pause
