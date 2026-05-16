@echo off
echo ========================================
echo   GeoGwoIME Uninstall Script
echo ========================================
echo.

net session >nul 2>&1
if %errorLevel% neq 0 (
    echo [ERROR] Please run as Administrator!
    echo Right-click -^> Run as administrator
    pause
    exit /b 1
)

echo Removing registry entries...
reg delete "HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\IME\GeoGwoIME" /f >nul 2>&1
echo Registry entries removed

echo.
echo ========================================
echo   Uninstall Complete!
echo ========================================
echo.
echo Please manually remove keyboard:
echo Settings -^> Time ^& Language -^> Language
echo Remove GeoGwoIME keyboard
echo.
pause
