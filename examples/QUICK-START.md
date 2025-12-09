# 🚀 Быстрый старт: Создание Web API за 5 минут

Это краткое руководство поможет вам создать ваш первый ASP.NET Core Web API.

## Предварительные требования

1. **.NET 8 SDK** установлен ([скачать здесь](https://dotnet.microsoft.com/download/dotnet/8.0))
2. Проверьте установку:
   ```bash
   dotnet --version
   ```
   Должно вывести версию вида `8.x.x`

## Шаги

### 1. Создайте новый проект

```bash
# Создайте новую папку для проекта
mkdir MyFirstApi
cd MyFirstApi

# Создайте проект Web API
dotnet new webapi -n MyFirstApi

# Перейдите в папку проекта
cd MyFirstApi
```

### 2. Запустите проект

```bash
dotnet run
```

Вы увидите:
```
Now listening on: http://localhost:5000
Now listening on: https://localhost:5001
```

### 3. Протестируйте API

Откройте браузер и перейдите на:

**Swagger UI (интерактивная документация):**
```
http://localhost:5000/swagger
```

**Тестовый эндпоинт:**
```
http://localhost:5000/weatherforecast
```

Вы увидите JSON с прогнозом погоды!

## Структура проекта

```
MyFirstApi/
├── Controllers/
│   └── WeatherForecastController.cs   # Контроллер с методами API
├── Properties/
│   └── launchSettings.json             # Настройки запуска
├── appsettings.json                    # Конфигурация приложения
├── Program.cs                          # Точка входа, настройка middleware
├── MyFirstApi.csproj                   # Файл проекта .NET
└── WeatherForecast.cs                  # Модель данных
```

## Ключевые файлы

### `Program.cs` - Точка входа

```csharp
var builder = WebApplication.CreateBuilder(args);

// Регистрация сервисов
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Настройка middleware pipeline
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();
```

### `Controllers/WeatherForecastController.cs` - Контроллер

```csharp
[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    [HttpGet]
    public IEnumerable<WeatherForecast> Get()
    {
        // Возвращает массив объектов WeatherForecast
    }
}
```

## Следующие шаги

Теперь вы можете:

1. **Модуль 2:** Создать свой собственный контроллер (например, `ProductsController`)
2. **Модуль 3:** Подключить базу данных (Entity Framework Core)
3. **Модуль 4:** Улучшить архитектуру (Repository Pattern)
4. **Модуль 5:** Добавить валидацию и обработку ошибок

Смотрите полное руководство в файле `ASP-NET-CORE-WEB-API-GUIDE.md`!

## Полезные команды

```bash
# Запустить проект
dotnet run

# Собрать проект
dotnet build

# Восстановить пакеты
dotnet restore

# Создать новый контроллер (через шаблон)
dotnet new apicontroller -n ProductsController -o Controllers

# Добавить NuGet пакет
dotnet add package Microsoft.EntityFrameworkCore.Sqlite

# Посмотреть установленные пакеты
dotnet list package
```

## Тестирование через curl

```bash
# GET запрос
curl http://localhost:5000/weatherforecast

# POST запрос (пример)
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Laptop","price":1200.00,"stock":10}'

# PUT запрос
curl -X PUT http://localhost:5000/api/products/1 \
  -H "Content-Type: application/json" \
  -d '{"id":1,"name":"Updated Laptop","price":1100.00,"stock":15}'

# DELETE запрос
curl -X DELETE http://localhost:5000/api/products/1
```

## Горячие клавиши для остановки

- **Windows/Linux:** `Ctrl + C`
- **macOS:** `Cmd + C`

---

**🎉 Поздравляю! Вы создали свой первый Web API!**

Теперь изучите примеры в папке `examples/` для продвинутых техник.
