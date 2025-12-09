# ⚡ Шпаргалка по командам ASP.NET Core Web API

Справочник по наиболее используемым командам для разработки Web API на ASP.NET Core.

---

## 🎯 Проект

### Создание проекта

```bash
# Создать новый Web API проект
dotnet new webapi -n MyApiProject

# Создать Web API с минимальными API (Minimal APIs)
dotnet new webapi -minimal -n MyMinimalApi

# Создать проект в текущей папке
dotnet new webapi

# Создать с конкретной версией .NET
dotnet new webapi -f net8.0 -n MyApi
```

### Запуск и сборка

```bash
# Запустить проект (режим разработки)
dotnet run

# Запустить на конкретном порту
dotnet run --urls "http://localhost:3000"

# Сборка проекта
dotnet build

# Сборка для Release
dotnet build -c Release

# Очистка проекта
dotnet clean

# Восстановить зависимости
dotnet restore
```

### Публикация

```bash
# Опубликовать для развертывания
dotnet publish -c Release -o ./publish

# Опубликовать self-contained (со всеми зависимостями)
dotnet publish -c Release -r linux-x64 --self-contained

# Опубликовать single-file
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

---

## 📦 NuGet пакеты

### Установка пакетов

```bash
# Добавить пакет
dotnet add package PackageName

# Добавить конкретную версию
dotnet add package PackageName --version 8.0.0

# Entity Framework Core для SQLite
dotnet add package Microsoft.EntityFrameworkCore.Sqlite

# Entity Framework Core для SQL Server
dotnet add package Microsoft.EntityFrameworkCore.SqlServer

# Entity Framework Core для PostgreSQL
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL

# EF Core Design (для миграций)
dotnet add package Microsoft.EntityFrameworkCore.Design

# JWT Authentication
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer

# Swagger (обычно уже включен)
dotnet add package Swashbuckle.AspNetCore

# AutoMapper
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection

# FluentValidation
dotnet add package FluentValidation.AspNetCore

# Serilog для логирования
dotnet add package Serilog.AspNetCore
dotnet add package Serilog.Sinks.Console
dotnet add package Serilog.Sinks.File
```

### Управление пакетами

```bash
# Посмотреть установленные пакеты
dotnet list package

# Посмотреть устаревшие пакеты
dotnet list package --outdated

# Удалить пакет
dotnet remove package PackageName

# Обновить пакет
dotnet add package PackageName
```

---

## 🗄️ Entity Framework Core

### Установка инструментов

```bash
# Установить EF Core CLI tools глобально
dotnet tool install --global dotnet-ef

# Обновить EF Core tools
dotnet tool update --global dotnet-ef

# Проверить версию
dotnet ef --version
```

### Миграции

```bash
# Создать новую миграцию
dotnet ef migrations add MigrationName

# Создать миграцию с выводом SQL
dotnet ef migrations add MigrationName --verbose

# Применить миграции к базе данных
dotnet ef database update

# Применить конкретную миграцию
dotnet ef database update MigrationName

# Откатить последнюю миграцию
dotnet ef database update PreviousMigrationName

# Откатить все миграции
dotnet ef database update 0

# Удалить последнюю миграцию (если не применена)
dotnet ef migrations remove

# Список всех миграций
dotnet ef migrations list

# Сгенерировать SQL-скрипт из миграций
dotnet ef migrations script

# Сгенерировать SQL от конкретной миграции
dotnet ef migrations script InitialMigration FinalMigration
```

### База данных

```bash
# Создать базу данных
dotnet ef database update

# Удалить базу данных
dotnet ef database drop

# Информация о базе данных
dotnet ef dbcontext info

# Список всех DbContext'ов
dotnet ef dbcontext list

# Генерация кода из существующей БД (Scaffold)
dotnet ef dbcontext scaffold "ConnectionString" Microsoft.EntityFrameworkCore.SqlServer -o Models
```

---

## 🧪 Тестирование

### Создание тестового проекта

```bash
# Создать xUnit тест проект
dotnet new xunit -n MyApi.Tests

# Создать NUnit тест проект
dotnet new nunit -n MyApi.Tests

# Создать MSTest проект
dotnet new mstest -n MyApi.Tests

# Добавить ссылку на основной проект
cd MyApi.Tests
dotnet add reference ../MyApi/MyApi.csproj
```

### Запуск тестов

```bash
# Запустить все тесты
dotnet test

# Запустить с детальным выводом
dotnet test --verbosity detailed

# Запустить конкретный тестовый проект
dotnet test MyApi.Tests/MyApi.Tests.csproj

# Запустить с coverage (покрытием кода)
dotnet test --collect:"XPlat Code Coverage"

# Запустить конкретный тест
dotnet test --filter "FullyQualifiedName~MyNamespace.MyTestClass.MyTestMethod"
```

---

## 🔧 Scaffolding (генерация кода)

### Контроллеры

```bash
# Установить инструменты генерации
dotnet tool install --global dotnet-aspnet-codegenerator

# Создать API контроллер (пустой)
dotnet aspnet-codegenerator controller -name ProductsController -api -outDir Controllers

# Создать контроллер с CRUD и EF Core
dotnet aspnet-codegenerator controller -name ProductsController -api -m Product -dc AppDbContext -outDir Controllers

# Создать Razor Pages
dotnet aspnet-codegenerator razorpage -m Product -dc AppDbContext -outDir Pages/Products
```

---

## 🐳 Docker

### Создание образа

```bash
# Создать Dockerfile (обычно уже есть в проекте)
# Посмотрите пример ниже

# Собрать Docker образ
docker build -t myapi:latest .

# Собрать с конкретным тегом
docker build -t myapi:v1.0.0 .

# Запустить контейнер
docker run -d -p 8080:80 --name myapi-container myapi:latest

# Запустить с environment variables
docker run -d -p 8080:80 -e ASPNETCORE_ENVIRONMENT=Production myapi:latest

# Остановить контейнер
docker stop myapi-container

# Посмотреть логи
docker logs myapi-container

# Удалить контейнер
docker rm myapi-container
```

### Docker Compose

```bash
# Запустить сервисы
docker-compose up

# Запустить в фоновом режиме
docker-compose up -d

# Остановить сервисы
docker-compose down

# Пересобрать и запустить
docker-compose up --build

# Посмотреть логи
docker-compose logs -f
```

---

## 📝 Генерация шаблонов

### Файлы конфигурации

```bash
# Создать .gitignore для .NET
dotnet new gitignore

# Создать solution файл
dotnet new sln -n MySolution

# Добавить проект в solution
dotnet sln add MyApi/MyApi.csproj

# Создать EditorConfig
dotnet new editorconfig
```

### Посмотреть доступные шаблоны

```bash
# Список всех шаблонов
dotnet new list

# Поиск шаблонов
dotnet new list web

# Информация о конкретном шаблоне
dotnet new webapi --help
```

---

## 🔍 Информация и диагностика

### Информация о проекте

```bash
# Версия .NET SDK
dotnet --version

# Подробная информация о .NET
dotnet --info

# Список установленных SDK
dotnet --list-sdks

# Список установленных runtime
dotnet --list-runtimes
```

### Анализ кода

```bash
# Проверка форматирования кода
dotnet format

# Применить форматирование
dotnet format --verify-no-changes

# Анализ безопасности (поиск уязвимых пакетов)
dotnet list package --vulnerable
```

---

## 🌐 Переменные окружения

### Настройка окружения

```bash
# Linux/macOS
export ASPNETCORE_ENVIRONMENT=Development
export ASPNETCORE_URLS="http://localhost:5000"

# Windows (PowerShell)
$env:ASPNETCORE_ENVIRONMENT="Development"
$env:ASPNETCORE_URLS="http://localhost:5000"

# Windows (CMD)
set ASPNETCORE_ENVIRONMENT=Development
set ASPNETCORE_URLS=http://localhost:5000
```

### Запуск с переменными

```bash
# Одной командой (Linux/macOS)
ASPNETCORE_ENVIRONMENT=Production dotnet run

# Одной командой (Windows PowerShell)
$env:ASPNETCORE_ENVIRONMENT="Production"; dotnet run
```

---

## 📊 Полезные алиасы (для ~/.bashrc или ~/.zshrc)

```bash
# Добавьте в ваш shell config файл
alias dnr='dotnet run'
alias dnb='dotnet build'
alias dnt='dotnet test'
alias dnw='dotnet watch run'
alias dnc='dotnet clean'

# EF Core
alias efm='dotnet ef migrations add'
alias efu='dotnet ef database update'
alias efd='dotnet ef database drop'
```

---

## 🎓 Примеры частых сценариев

### Создание нового проекта с нуля

```bash
# 1. Создать проект
dotnet new webapi -n ProductsApi
cd ProductsApi

# 2. Добавить Entity Framework Core
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet tool install --global dotnet-ef

# 3. Создать первую миграцию
dotnet ef migrations add InitialCreate

# 4. Применить миграцию
dotnet ef database update

# 5. Запустить
dotnet run
```

### Обновление проекта на новую версию .NET

```bash
# 1. Обновить global.json (если есть)
# Отредактируйте вручную или удалите файл

# 2. Обновить .csproj файл
# Измените <TargetFramework>net7.0</TargetFramework> на net8.0

# 3. Обновить пакеты
dotnet list package --outdated
dotnet add package PackageName

# 4. Пересобрать
dotnet clean
dotnet restore
dotnet build
```

### Добавление нового endpoint'а

```bash
# Нет команды - создайте вручную в контроллере
# Или используйте scaffolding:
dotnet aspnet-codegenerator controller -name OrdersController -api -outDir Controllers
```

---

## 🔗 Дополнительные ресурсы

- [Официальная документация .NET CLI](https://learn.microsoft.com/en-us/dotnet/core/tools/)
- [Entity Framework Core CLI](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)
- [ASP.NET Core документация](https://learn.microsoft.com/en-us/aspnet/core/)

---

**Совет:** Добавьте эту шпаргалку в закладки для быстрого доступа! 🚀
