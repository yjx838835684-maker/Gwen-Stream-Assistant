@echo off
rem Repairs Sunshine pairing when the client reports
rem "Certificate verification failed" (usually clock skew between phone and PC).
rem ASCII only: a Chinese .cmd with chcp inside breaks cmd parsing.
title Gwen - repair pairing certificate
setlocal
if /i "%~1"=="--elevated" goto run
net session >nul 2>&1
if not errorlevel 1 goto run
echo Requesting administrator rights...
powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "Start-Process -FilePath '%~f0' -ArgumentList '--elevated' -Verb RunAs"
exit /b
:run
echo.
echo === Gwen: repairing the Sunshine pairing certificate ===
echo.
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0install\Fix-Pairing-Cert.ps1"
echo.
echo Exit code: %errorlevel%
echo.
echo Done. On the phone: delete this PC from Moonlight, then add it again and pair.
echo.
pause
