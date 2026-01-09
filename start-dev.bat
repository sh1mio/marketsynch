@echo off
echo Запуск frontend и backend вместе...
echo.

REM Запуск backend в новом окне
echo Запуск backend на http://localhost:5190...
start "Backend Server" cmd /k "cd backend-main\API && dotnet run --launch-profile http"

REM Небольшая задержка
timeout /t 3 /nobreak >nul

REM Запуск frontend в новом окне
echo Запуск frontend на http://localhost:3000...
start "Frontend Server" cmd /k "cd frontend-main && npm start"

echo.
echo Оба сервера запущены в отдельных окнах!
echo Backend: http://localhost:5190
echo Frontend: http://localhost:3000
echo.
echo Для остановки закройте окна с серверами
pause

