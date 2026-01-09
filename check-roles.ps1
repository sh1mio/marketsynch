# Скрипт для проверки наличия ролей в базе данных
Write-Host "Проверка ролей в базе данных..." -ForegroundColor Green
Write-Host ""

$apiUrl = "http://localhost:5190/api/Roles"

try {
    $response = Invoke-RestMethod -Uri $apiUrl -Method Get -ContentType "application/json"
    
    Write-Host "Найденные роли:" -ForegroundColor Cyan
    Write-Host ""
    
    $hasUserRole = $false
    
    foreach ($role in $response.items) {
        Write-Host "  - $($role.name) (ID: $($role.id))" -ForegroundColor Yellow
        
        if ($role.name -eq "User") {
            $hasUserRole = $true
            Write-Host "    ✓ Роль 'User' найдена!" -ForegroundColor Green
        }
    }
    
    Write-Host ""
    
    if (-not $hasUserRole) {
        Write-Host "⚠ Роль 'User' НЕ найдена в базе данных!" -ForegroundColor Red
        Write-Host "  Но не волнуйтесь - она будет создана автоматически при следующей регистрации." -ForegroundColor Yellow
    } else {
        Write-Host "✓ Все в порядке! Роль 'User' существует." -ForegroundColor Green
    }
    
} catch {
    Write-Host "Ошибка при подключении к API:" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    Write-Host ""
    Write-Host "Убедитесь, что:" -ForegroundColor Yellow
    Write-Host "  1. Backend запущен на http://localhost:5190" -ForegroundColor Yellow
    Write-Host "  2. CORS настроен правильно" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "Нажмите любую клавишу для выхода..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

