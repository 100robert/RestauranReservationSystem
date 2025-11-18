@echo off
echo ========================================
echo Instalador de Entity Framework 6.4.4
echo ========================================
echo.
echo IMPORTANTE: Cierra Visual Studio antes de continuar
echo.
pause

echo Ejecutando instalacion...
powershell -ExecutionPolicy Bypass -File "%~dp0Install-EntityFramework.ps1"

pause
