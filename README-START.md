# Инструкция по запуску проекта

## Быстрый запуск

### Вариант 1: Использование скрипта (Windows)

**Способ A: PowerShell скрипт**
```powershell
.\start-dev.ps1
```

**Способ B: Batch файл (проще)**
```cmd
start-dev.bat
```

### Вариант 2: Ручной запуск

#### 1. Запуск Backend (C# .NET)

Откройте терминал в папке `backend-main/API` и выполните:
```bash
cd backend-main\API
dotnet run --launch-profile http
```

Backend будет доступен по адресу: **http://localhost:5190**

#### 2. Запуск Frontend (React)

Откройте **новый** терминал в папке `frontend-main` и выполните:
```bash
cd frontend-main
npm start
```

Frontend будет доступен по адресу: **http://localhost:3000**

## Порты

- **Backend API**: http://localhost:5190
- **Frontend**: http://localhost:3000

## Примечания

- Убедитесь, что у вас установлены:
  - .NET SDK (для backend)
  - Node.js и npm (для frontend)
- Frontend автоматически подключается к backend на порту 5190
- Для остановки серверов используйте `Ctrl+C` в соответствующих терминалах

