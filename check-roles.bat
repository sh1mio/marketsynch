@echo off
echo Проверка ролей в базе данных...
echo.

powershell -ExecutionPolicy Bypass -File "%~dp0check-roles.ps1"

pause

