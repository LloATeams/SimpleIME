@echo off
echo ========================================
echo   GeoGwoIME Build Script
echo ========================================
echo.

dotnet build "%~dp0SimpleIME.csproj" -c Release

if %errorLevel% equ 0 (
    echo.
    echo Build successful!
    echo Output: bin\Release\net8.0-windows\GeoGwoIME.exe
) else (
    echo.
    echo Build failed!
)
echo.
pause
