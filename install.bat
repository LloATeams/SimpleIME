@echo off
echo ========================================
echo   GeoGwoIME Install Script
echo ========================================
echo.

net session >nul 2>&1
if %errorLevel% neq 0 (
    echo [ERROR] Please run as Administrator!
    echo Right-click -^> Run as administrator
    pause
    exit /b 1
)

set "EXE_PATH=%~dp0bin\Release\net8.0-windows\GeoGwoIME.exe"
if not exist "%EXE_PATH%" (
    echo [ERROR] GeoGwoIME.exe not found!
    echo Please run build.bat first
    pause
    exit /b 1
)

echo Creating registry file...
set "REG_FILE=%~dp0GeoGwoIME.reg"

(
echo Windows Registry Editor Version 5.00
echo.
echo [HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\IME\GeoGwoIME]
echo "GEM"=dword:00000001
echo "Autostart"=dword:00000001
echo.
echo [HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\IME\GeoGwoIME\Config]
echo "EXE Path"="%EXE_PATH%"
echo "IME Name"="GeoGwo"
) > "%REG_FILE%"

echo Registry file created: %REG_FILE%
echo.
echo Importing registry...
reg import "%REG_FILE%" >nul 2>&1
if %errorLevel% equ 0 (
    echo Registry imported successfully
) else (
    echo [WARNING] Registry import failed
)

echo.
echo ========================================
echo   Install Complete!
echo ========================================
echo.
echo Next steps:
echo 1. Settings -^> Time ^& Language -^> Language
echo 2. Choose Chinese ^(Simplified^) -^> Options
echo 3. Add Keyboard -^> Select GeoGwoIME
echo.
pause
