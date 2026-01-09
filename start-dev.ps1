# Скрипт для запуска frontend и backend вместе
Write-Host "Запуск frontend и backend..." -ForegroundColor Green
Write-Host ""

# Получаем текущую директорию
$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptPath

# Запуск backend в новом окне
Write-Host "Запуск backend на http://localhost:5190..." -ForegroundColor Yellow
$backendPath = Join-Path $scriptPath "backend-main\API"
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$backendPath'; dotnet run --launch-profile http"

# Небольшая задержка перед запуском frontend
Start-Sleep -Seconds 3

# Запуск frontend в новом окне
Write-Host "Запуск frontend на http://localhost:3000..." -ForegroundColor Yellow
$frontendPath = Join-Path $scriptPath "frontend-main"
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$frontendPath'; npm start"

Write-Host ""
Write-Host "Оба сервера запущены в отдельных окнах!" -ForegroundColor Green
Write-Host "Backend: http://localhost:5190" -ForegroundColor Cyan
Write-Host "Frontend: http://localhost:3000" -ForegroundColor Cyan
Write-Host ""
Write-Host "Для остановки закройте окна с серверами" -ForegroundColor Yellow
Write-Host ""

