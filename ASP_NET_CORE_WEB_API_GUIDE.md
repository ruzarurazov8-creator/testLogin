# Учебный план: ASP.NET Core Web API с нуля

> **Добро пожаловать!** Этот план поможет вам освоить создание современных Web API на ASP.NET Core. Мы пройдем путь от первого "Hello World" до архитектурно правильного приложения с базой данных, валидацией и обработкой ошибок.

---

## 1. Введение и выбор технологии

### Что такое ASP.NET Core Web API?

**ASP.NET Core Web API** — это фреймворк от Microsoft для создания RESTful API на платформе .NET. Он позволяет создавать HTTP-сервисы, которые могут быть использованы различными клиентами: веб-приложениями, мобильными приложениями, микросервисами и другими системами.

**Место в экосистеме .NET:**
- **ASP.NET Core MVC** — для веб-приложений с HTML-интерфейсом
- **ASP.NET Core Web API** — для REST API (JSON/XML)
- **Blazor** — для интерактивных веб-UI на C#
- **gRPC** — для высокопроизводительных RPC-сервисов

Web API идеально подходит, когда вам нужно:
- Создать backend для SPA (React, Vue, Angular)
- Построить микросервисную архитектуру
- Предоставить API для мобильных приложений
- Интегрировать различные системы через HTTP

### Выбор версии .NET

**Рекомендация: .NET 8 LTS** (или новее, если доступна)

**Почему LTS?**
- **LTS (Long Term Support)** версии поддерживаются минимум 3 года
- Гарантированы обновления безопасности и исправления багов
- Стабильность для production-приложений
- .NET 8 LTS поддерживается до ноября 2026 года

**Цикл поддержки:**
- **LTS версии:** поддержка 3 года (например, .NET 6, .NET 8)
- **Current версии:** поддержка 18 месяцев (например, .NET 7, .NET 9)
- Новые LTS версии выходят каждые 2 года

**Проверка версии:**
```bash
dotnet --version
# Должно показать 8.0.x или выше
```

---

## 2. Подготовка окружения

### Необходимые инструменты

1. **.NET SDK 8.0 или выше**
   - Скачать: https://dotnet.microsoft.com/download
   - Включает runtime, SDK и CLI

2. **IDE (выберите один):**
   - **Visual Studio 2022** (Windows/Mac) — полнофункциональная IDE
   - **Visual Studio Code** (кроссплатформенная) + расширение C# Dev Kit
   - **JetBrains Rider** (платная, кроссплатформенная)

3. **Инструменты для тестирования API:**
   - **Swagger UI** (встроен в шаблон проекта)
   - **Postman** или **Insomnia** — для ручного тестирования
   - **curl** или **httpie** — для командной строки

4. **База данных (для модуля 3):**
   - **SQLite** (встроена, не требует установки)
   - **PostgreSQL** (рекомендуется для production)
   - **SQL Server** (если используете Windows)

### Проверка установки

```bash
# Проверка версии SDK
dotnet --version

# Подробная информация о установке
dotnet --info

# Проверка установленных шаблонов
dotnet new list
```

**Ожидаемый вывод `dotnet --info`:**
```
.NET SDK:
 Version: 8.0.xxx
 ...
Runtime Environment:
 OS Name:     Windows/Linux/macOS
 OS Version:  ...
```

---

## 3. Модуль 1: От нуля к первому API за 5 минут

### Концепция: Модель MVC в контексте API

В ASP.NET Core Web API используется упрощенная модель MVC:

- **Model** — данные (DTO, Entity)
- **Controller** — обрабатывает HTTP-запросы
- **View** — отсутствует (возвращаем JSON/XML вместо HTML)

**Поток запроса:**
```
HTTP Request → Routing → Controller → Action Method → Result (JSON) → HTTP Response
```

**Контроллер** — класс, наследующий `ControllerBase`, содержит методы-действия (Actions).

**Action** — публичный метод контроллера, обрабатывающий конкретный HTTP-запрос (GET, POST, PUT, DELETE).

**Result** — возвращаемое значение (обычно `IActionResult` или конкретный тип, который сериализуется в JSON).

### Практика: Создание первого проекта

#### Шаг 1: Создание проекта

```bash
# Создаем новый проект Web API
dotnet new webapi -n MyFirstApi

# Переходим в директорию проекта
cd MyFirstApi

# Запускаем проект
dotnet run
```

**Что произошло?**
- Создан проект с базовой структурой
- Добавлены необходимые NuGet пакеты
- Настроена маршрутизация и Swagger

#### Шаг 2: Разбор структуры проекта

**`Program.cs`** — точка входа приложения (заменил `Startup.cs` в .NET 6+):

```csharp
var builder = WebApplication.CreateBuilder(args);

// Добавление сервисов в контейнер DI
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Настройка pipeline middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers(); // Регистрация маршрутов для контроллеров

app.Run();
```

**Что происходит:**
- `AddControllers()` — регистрирует контроллеры
- `AddSwaggerGen()` — генерирует документацию OpenAPI
- `MapControllers()` — находит все контроллеры и регистрирует их маршруты
- Middleware выполняется в порядке объявления

**`WeatherForecastController.cs`** — пример контроллера:

```csharp
[ApiController]
[Route("api/[controller]")]
public class WeatherForecastController : ControllerBase
{
    [HttpGet]
    public IEnumerable<WeatherForecast> Get()
    {
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        })
        .ToArray();
    }
}
```

**Разбор атрибутов:**
- `[ApiController]` — включает автоматическую валидацию модели, привязку параметров
- `[Route("api/[controller]")]` — базовый маршрут (`[controller]` заменяется на имя контроллера без "Controller")
- `[HttpGet]` — метод обрабатывает GET-запросы

#### Шаг 3: Запуск и тестирование

**Запуск:**
```bash
dotnet run
```

**Вывод:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
      Now listening on: http://localhost:5000
```

**Тестирование:**

1. **Через браузер:**
   - Откройте: `https://localhost:5001/swagger`
   - Вы увидите Swagger UI с документацией API
   - Нажмите "Try it out" на `GET /api/WeatherForecast`

2. **Через curl:**
```bash
curl https://localhost:5001/api/WeatherForecast
```

3. **Через браузер напрямую:**
```
https://localhost:5001/api/WeatherForecast
```

**Результат (JSON):**
```json
[
  {
    "date": "2024-01-15",
    "temperatureC": 25,
    "temperatureF": 77,
    "summary": "Warm"
  },
  ...
]
```

---

## 4. Модуль 2: Строим кирпичики API — Модели, Контроллеры, Маршрутизация

### Концепция: Модели, Контроллеры и REST

**Model (DTO — Data Transfer Object):**
- Представляет структуру данных, передаваемых между клиентом и сервером
- Обычно простые классы с свойствами
- Может содержать атрибуты валидации

**Controller:**
- Обрабатывает HTTP-запросы
- Содержит методы-действия (Actions)
- Возвращает данные клиенту

**REST принципы:**
- **GET** — получение данных (безопасный, идемпотентный)
- **POST** — создание нового ресурса
- **PUT** — полное обновление ресурса (идемпотентный)
- **PATCH** — частичное обновление
- **DELETE** — удаление ресурса (идемпотентный)

**Маршрутизация:**
- Определяет, какой Action обработает запрос
- Основана на HTTP-методе и URL-пути
- Конвенция: `api/[controller]/[action]?[id]`

### Практика: Создание API для продуктов

#### Шаг 1: Создание модели

Создайте файл `Models/Product.cs`:

```csharp
namespace MyFirstApi.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
}
```

#### Шаг 2: Создание контроллера

Создайте файл `Controllers/ProductsController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Models;

namespace MyFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    // Временное хранилище в памяти (заменим на БД в следующем модуле)
    private static readonly List<Product> Products = new()
    {
        new Product { Id = 1, Name = "Ноутбук", Price = 50000, Description = "Игровой ноутбук" },
        new Product { Id = 2, Name = "Мышь", Price = 1500, Description = "Беспроводная мышь" },
        new Product { Id = 3, Name = "Клавиатура", Price = 3000, Description = "Механическая клавиатура" }
    };

    // GET: api/products
    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll()
    {
        return Ok(Products);
    }

    // GET: api/products/5
    [HttpGet("{id}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        
        if (product == null)
        {
            return NotFound($"Продукт с ID {id} не найден.");
        }
        
        return Ok(product);
    }

    // POST: api/products
    [HttpPost]
    public ActionResult<Product> Create(Product product)
    {
        // Генерируем новый ID
        product.Id = Products.Count > 0 ? Products.Max(p => p.Id) + 1 : 1;
        Products.Add(product);
        
        // Возвращаем созданный продукт и статус 201 Created
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    // PUT: api/products/5
    [HttpPut("{id}")]
    public IActionResult Update(int id, Product product)
    {
        var existingProduct = Products.FirstOrDefault(p => p.Id == id);
        
        if (existingProduct == null)
        {
            return NotFound($"Продукт с ID {id} не найден.");
        }
        
        existingProduct.Name = product.Name;
        existingProduct.Price = product.Price;
        existingProduct.Description = product.Description;
        
        return NoContent(); // 204 No Content
    }

    // DELETE: api/products/5
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        
        if (product == null)
        {
            return NotFound($"Продукт с ID {id} не найден.");
        }
        
        Products.Remove(product);
        return NoContent(); // 204 No Content
    }
}
```

#### Шаг 3: Понимание маршрутизации

**Как работает маршрутизация:**

1. **Базовый маршрут:** `[Route("api/[controller]")]`
   - `[controller]` заменяется на `Products` (имя контроллера без суффикса "Controller")
   - Результат: `api/products`

2. **Методы маршрутизации:**
   - `[HttpGet]` → `GET api/products`
   - `[HttpGet("{id}")]` → `GET api/products/5`
   - `[HttpPost]` → `POST api/products`
   - `[HttpPut("{id}")]` → `PUT api/products/5`
   - `[HttpDelete("{id}")]` → `DELETE api/products/5`

3. **Параметры маршрута:**
   - `{id}` в атрибуте маршрута связывается с параметром метода `int id`

**Типы возвращаемых значений:**
- `ActionResult<T>` — позволяет возвращать разные статус-коды
- `Ok(T)` — 200 OK с телом
- `CreatedAtAction()` — 201 Created (для POST)
- `NotFound()` — 404 Not Found
- `NoContent()` — 204 No Content (для PUT/DELETE)
- `BadRequest()` — 400 Bad Request

#### Шаг 4: Тестирование

**Запустите проект и протестируйте в Swagger:**

1. **GET все продукты:**
   ```
   GET https://localhost:5001/api/products
   ```

2. **GET продукт по ID:**
   ```
   GET https://localhost:5001/api/products/1
   ```

3. **POST новый продукт:**
   ```
   POST https://localhost:5001/api/products
   Body (JSON):
   {
     "name": "Монитор",
     "price": 15000,
     "description": "27 дюймов, 4K"
   }
   ```

4. **PUT обновление:**
   ```
   PUT https://localhost:5001/api/products/1
   Body (JSON):
   {
     "name": "Ноутбук обновленный",
     "price": 55000,
     "description": "Игровой ноутбук Pro"
   }
   ```

5. **DELETE удаление:**
   ```
   DELETE https://localhost:5001/api/products/3
   ```

---

## 5. Модуль 3: Работа с данными — от памяти к базе

### Концепция: База данных и ORM

**Зачем нужна база данных?**
- Постоянное хранение данных (не теряется при перезапуске)
- Масштабируемость (большие объемы данных)
- Целостность данных (транзакции, ограничения)
- Производительность (индексы, оптимизация запросов)

**Что такое ORM (Object-Relational Mapping)?**
- Технология, которая связывает объекты C# с таблицами БД
- Позволяет работать с БД через код, а не SQL напрямую
- **Entity Framework Core** — официальный ORM от Microsoft

**Преимущества EF Core:**
- Работа с объектами вместо SQL
- Автоматическая генерация SQL
- Миграции (версионирование схемы БД)
- Поддержка разных БД через провайдеры

### Практика: Интеграция Entity Framework Core

#### Шаг 1: Установка пакетов

```bash
# Установка EF Core и инструментов для миграций
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Design

# Выберите провайдер БД (один из вариантов):

# Вариант 1: SQLite (проще всего для начала)
dotnet add package Microsoft.EntityFrameworkCore.Sqlite

# Вариант 2: PostgreSQL (рекомендуется для production)
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL

# Вариант 3: SQL Server
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
```

#### Шаг 2: Создание DbContext

Создайте файл `Data/AppDbContext.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Models;

namespace MyFirstApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // DbSet представляет таблицу в БД
    public DbSet<Product> Products { get; set; }

    // Опционально: настройка моделей
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Пример настройки
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
        });
    }
}
```

**Что такое DbContext?**
- Представляет сессию с БД
- Отслеживает изменения сущностей
- Выполняет запросы и сохраняет изменения

#### Шаг 3: Настройка подключения

**Для SQLite** — добавьте в `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=products.db"
  }
}
```

**Для PostgreSQL** — пример:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=MyApiDb;Username=postgres;Password=your_password"
  }
}
```

**Регистрация в `Program.cs`:**

```csharp
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрация DbContext в DI-контейнере
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Для PostgreSQL:
// builder.Services.AddDbContext<AppDbContext>(options =>
//     options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// ... остальной код
```

#### Шаг 4: Миграции

**Миграции** — это способ версионировать схему БД через код.

```bash
# Установка инструментов EF (если еще не установлены)
dotnet tool install --global dotnet-ef

# Создание первой миграции
dotnet ef migrations add InitialCreate

# Применение миграции (создание БД)
dotnet ef database update
```

**Что произошло?**
- Создана папка `Migrations/` с файлами миграций
- Создана БД `products.db` (для SQLite)
- Таблица `Products` создана автоматически

**Структура миграции:**
```csharp
// Migrations/20240115120000_InitialCreate.cs
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Price = table.Column<decimal>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.Id);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Products");
    }
}
```

#### Шаг 5: Обновление контроллера для работы с БД

**Обновленный `ProductsController.cs`:**

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;
using MyFirstApi.Models;

namespace MyFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    // Dependency Injection: EF Core автоматически передаст AppDbContext
    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/products
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll()
    {
        // Асинхронный запрос к БД
        return await _context.Products.ToListAsync();
    }

    // GET: api/products/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var product = await _context.Products.FindAsync(id);
        
        if (product == null)
        {
            return NotFound($"Продукт с ID {id} не найден.");
        }
        
        return product;
    }

    // POST: api/products
    [HttpPost]
    public async Task<ActionResult<Product>> Create(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync(); // Сохранение в БД
        
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    // PUT: api/products/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Product product)
    {
        if (id != product.Id)
        {
            return BadRequest("ID в URL не совпадает с ID в теле запроса.");
        }

        _context.Entry(product).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ProductExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/products/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ProductExists(int id)
    {
        return _context.Products.Any(e => e.Id == id);
    }
}
```

**Ключевые изменения:**
- Используется `async/await` для асинхронных операций с БД
- `_context.Products` — доступ к таблице через DbSet
- `SaveChangesAsync()` — сохранение изменений в БД
- `FindAsync(id)` — поиск по первичному ключу

**Почему async/await?**
- Не блокирует поток выполнения
- Улучшает производительность при множественных запросах
- Стандарт для операций I/O в .NET

---

## 6. Модуль 4: Качество кода и архитектура

### Концепция: Разделение ответственности и Dependency Injection

**Проблема текущего подхода:**
- Контроллер напрямую работает с `DbContext`
- Логика работы с данными смешана с логикой HTTP
- Сложно тестировать
- Нарушение принципа единственной ответственности (SRP)

**Решение: Repository Pattern + Dependency Injection**

**Repository Pattern:**
- Инкапсулирует логику доступа к данным
- Контроллер работает с интерфейсом, а не с конкретной реализацией
- Легко заменить источник данных (БД → файл → API)

**Dependency Injection (DI):**
- Контроллер получает зависимости через конструктор
- .NET автоматически создает и передает объекты
- Упрощает тестирование (можно подменить реализацию)

**Преимущества:**
- Разделение ответственности
- Тестируемость
- Гибкость (легко менять реализацию)
- Переиспользование кода

### Практика: Внедрение Repository Pattern

#### Шаг 1: Создание интерфейса репозитория

Создайте файл `Repositories/IProductRepository.cs`:

```csharp
using MyFirstApi.Models;

namespace MyFirstApi.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
```

#### Шаг 2: Реализация репозитория

Создайте файл `Repositories/ProductRepository.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;
using MyFirstApi.Models;

namespace MyFirstApi.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task UpdateAsync(Product product)
    {
        _context.Entry(product).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Products.AnyAsync(e => e.Id == id);
    }
}
```

#### Шаг 3: Регистрация в DI-контейнере

**Обновленный `Program.cs`:**

```csharp
using MyFirstApi.Data;
using MyFirstApi.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Регистрация репозитория в DI-контейнере
builder.Services.AddScoped<IProductRepository, ProductRepository>();

var app = builder.Build();

// ... остальной код
```

**Типы регистрации сервисов:**
- `AddSingleton` — один экземпляр на все приложение
- `AddScoped` — один экземпляр на HTTP-запрос (рекомендуется для репозиториев)
- `AddTransient` — новый экземпляр при каждом запросе

**Почему `AddScoped`?**
- Один `DbContext` на запрос (важно для транзакций)
- Оптимальная производительность
- Изоляция данных между запросами

#### Шаг 4: Обновление контроллера

**Обновленный `ProductsController.cs`:**

```csharp
using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Models;
using MyFirstApi.Repositories;

namespace MyFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repository;

    public ProductsController(IProductRepository repository)
    {
        _repository = repository;
    }

    // GET: api/products
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll()
    {
        var products = await _repository.GetAllAsync();
        return Ok(products);
    }

    // GET: api/products/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        
        if (product == null)
        {
            return NotFound($"Продукт с ID {id} не найден.");
        }
        
        return Ok(product);
    }

    // POST: api/products
    [HttpPost]
    public async Task<ActionResult<Product>> Create(Product product)
    {
        var createdProduct = await _repository.CreateAsync(product);
        return CreatedAtAction(nameof(GetById), new { id = createdProduct.Id }, createdProduct);
    }

    // PUT: api/products/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Product product)
    {
        if (id != product.Id)
        {
            return BadRequest("ID в URL не совпадает с ID в теле запроса.");
        }

        if (!await _repository.ExistsAsync(id))
        {
            return NotFound();
        }

        await _repository.UpdateAsync(product);
        return NoContent();
    }

    // DELETE: api/products/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _repository.ExistsAsync(id))
        {
            return NotFound();
        }

        await _repository.DeleteAsync(id);
        return NoContent();
    }
}
```

**Преимущества:**
- Контроллер стал тоньше и проще
- Логика работы с данными изолирована
- Легко тестировать (можно подменить `IProductRepository` моком)
- Легко добавить кэширование, логирование в репозиторий

---

## 7. Модуль 5: Валидация, обработка ошибок и документация

### Концепция: Валидация и обработка ошибок

**Валидация входных данных:**
- Защита от некорректных данных
- Улучшение UX (раннее обнаружение ошибок)
- Безопасность (защита от инъекций)

**Обработка ошибок:**
- Централизованная обработка исключений
- Единообразные ответы об ошибках
- Логирование для отладки

**Документация API:**
- Swagger/OpenAPI — автоматическая генерация документации
- Комментарии XML — описание методов и параметров
- Помогает разработчикам понять API

### Практика: Внедрение валидации и обработки ошибок

#### Шаг 1: Валидация модели

**Обновленная модель `Product.cs`:**

```csharp
using System.ComponentModel.DataAnnotations;

namespace MyFirstApi.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название продукта обязательно")]
    [MaxLength(200, ErrorMessage = "Название не должно превышать 200 символов")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Цена обязательна")]
    [Range(0.01, 1000000, ErrorMessage = "Цена должна быть от 0.01 до 1,000,000")]
    public decimal Price { get; set; }

    [MaxLength(1000, ErrorMessage = "Описание не должно превышать 1000 символов")]
    public string Description { get; set; } = string.Empty;
}
```

**Атрибуты валидации:**
- `[Required]` — обязательное поле
- `[MaxLength]` — максимальная длина строки
- `[Range]` — диапазон значений
- `[EmailAddress]` — валидация email
- `[RegularExpression]` — регулярное выражение

#### Шаг 2: Проверка валидации в контроллере

**Обновленный метод POST в контроллере:**

```csharp
[HttpPost]
public async Task<ActionResult<Product>> Create(Product product)
{
    // Автоматическая валидация благодаря [ApiController]
    if (!ModelState.IsValid)
    {
        return BadRequest(ModelState);
    }

    var createdProduct = await _repository.CreateAsync(product);
    return CreatedAtAction(nameof(GetById), new { id = createdProduct.Id }, createdProduct);
}
```

**Как это работает:**
- `[ApiController]` автоматически проверяет `ModelState`
- При ошибках валидации возвращается `400 Bad Request`
- Можно явно проверить `ModelState.IsValid`

**Пример ответа при ошибке:**
```json
{
  "errors": {
    "Name": ["Название продукта обязательно"],
    "Price": ["Цена должна быть от 0.01 до 1,000,000"]
  },
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred",
  "status": 400
}
```

#### Шаг 3: Централизованная обработка ошибок

**Создайте файл `Middleware/ExceptionHandlingMiddleware.cs`:**

```csharp
using System.Net;
using System.Text.Json;

namespace MyFirstApi.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Произошла ошибка: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var code = HttpStatusCode.InternalServerError; // 500
        var result = string.Empty;

        // Можно добавить обработку разных типов исключений
        // if (exception is NotFoundException) code = HttpStatusCode.NotFound;

        result = JsonSerializer.Serialize(new { error = exception.Message });
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;

        return context.Response.WriteAsync(result);
    }
}
```

**Регистрация в `Program.cs`:**

```csharp
// Добавьте перед app.UseHttpsRedirection()
app.UseMiddleware<ExceptionHandlingMiddleware>();
```

**Альтернатива: встроенный обработчик (проще):**

```csharp
// В Program.cs
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage(); // Детальная информация об ошибках
}
else
{
    app.UseExceptionHandler("/error"); // Производственный обработчик
}
```

#### Шаг 4: Документация API с Swagger

**Обновленный `Program.cs` для Swagger:**

```csharp
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "My First API",
        Version = "v1",
        Description = "API для управления продуктами",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Ваше имя",
            Email = "your.email@example.com"
        }
    });

    // Включение XML-комментариев
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});
```

**Включение XML-комментариев в `*.csproj`:**

```xml
<PropertyGroup>
  <GenerateDocumentationFile>true</GenerateDocumentationFile>
  <NoWarn>$(NoWarn);1591</NoWarn> <!-- Отключает предупреждения о отсутствующих комментариях -->
</PropertyGroup>
```

**Добавление комментариев к контроллеру:**

```csharp
/// <summary>
/// Контроллер для управления продуктами
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    /// <summary>
    /// Получить все продукты
    /// </summary>
    /// <returns>Список всех продуктов</returns>
    /// <response code="200">Успешное получение списка</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll()
    {
        // ...
    }

    /// <summary>
    /// Получить продукт по ID
    /// </summary>
    /// <param name="id">Идентификатор продукта</param>
    /// <returns>Продукт с указанным ID</returns>
    /// <response code="200">Продукт найден</response>
    /// <response code="404">Продукт не найден</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        // ...
    }
}
```

**Результат:**
- Swagger UI показывает описание методов
- Типы ответов документированы
- Параметры описаны

---

## 8. План самостоятельного развития

Поздравляю! Вы освоили основы ASP.NET Core Web API. Теперь вы готовы к более продвинутым темам.

### Следующие шаги (в порядке сложности):

#### Уровень 1: Безопасность и аутентификация
- **JWT (JSON Web Tokens)** — токен-базированная аутентификация
- **Identity** — система управления пользователями от Microsoft
- **Авторизация** — роли и политики доступа
- **HTTPS и безопасность** — защита от атак

**Ресурсы:**
- [Microsoft Docs: Authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/)

#### Уровень 2: Производительность и оптимизация
- **Кэширование** — Redis, Memory Cache
- **Асинхронное программирование** — углубленное изучение async/await
- **Пагинация** — разбиение больших списков на страницы
- **Фильтрация и сортировка** — эффективные запросы

#### Уровень 3: Тестирование
- **xUnit** — фреймворк для unit-тестов
- **Moq** — мокирование зависимостей
- **Integration Testing** — тестирование API end-to-end
- **Test-Driven Development (TDD)**

**Ресурсы:**
- [Microsoft Docs: Testing](https://learn.microsoft.com/en-us/aspnet/core/test/)

#### Уровень 4: Продвинутые архитектурные паттерны
- **Clean Architecture** — разделение на слои (Domain, Application, Infrastructure, Presentation)
- **CQRS (Command Query Responsibility Segregation)** — разделение чтения и записи
- **MediatR** — паттерн Mediator для обработки команд и запросов
- **AutoMapper** — маппинг объектов

#### Уровень 5: Микросервисы и облако
- **Docker** — контейнеризация приложения
- **Docker Compose** — оркестрация нескольких сервисов
- **Azure / AWS / GCP** — развертывание в облаке
- **API Gateway** — единая точка входа для микросервисов
- **Message Queues** — RabbitMQ, Azure Service Bus

#### Уровень 6: Мониторинг и логирование
- **Serilog** — продвинутое логирование
- **Application Insights** — мониторинг производительности
- **Health Checks** — проверка состояния приложения
- **OpenTelemetry** — распределенная трассировка

### Рекомендуемые ресурсы для дальнейшего обучения:

1. **Официальная документация:**
   - https://learn.microsoft.com/en-us/aspnet/core/

2. **Видео курсы:**
   - Pluralsight / Udemy курсы по ASP.NET Core
   - YouTube каналы: Nick Chapsas, IAmTimCorey

3. **Книги:**
   - "Pro ASP.NET Core" by Adam Freeman
   - "Clean Architecture" by Robert C. Martin

4. **Практика:**
   - Создайте собственный проект (блог, интернет-магазин, TODO-приложение)
   - Участвуйте в open-source проектах
   - Решайте задачи на LeetCode / HackerRank

### Чеклист готовности к production:

- [ ] Аутентификация и авторизация реализованы
- [ ] Валидация входных данных работает
- [ ] Обработка ошибок централизована
- [ ] Логирование настроено
- [ ] Тесты написаны (unit + integration)
- [ ] Документация API актуальна
- [ ] Безопасность проверена (HTTPS, CORS, защита от SQL-инъекций)
- [ ] Производительность оптимизирована (кэширование, индексы БД)
- [ ] Мониторинг настроен
- [ ] CI/CD pipeline настроен
- [ ] Приложение контейнеризировано (Docker)

---

## Заключение

Вы прошли путь от создания первого API до архитектурно правильного приложения с базой данных, валидацией и обработкой ошибок. Помните:

1. **Практика — ключ к мастерству.** Создавайте проекты, экспериментируйте.
2. **Понимайте "почему", а не только "как".** Это поможет принимать правильные решения.
3. **Следуйте best practices**, но не бойтесь нарушать правила, когда это оправдано.
4. **Читайте код других разработчиков** — учитесь на опыте сообщества.

**Удачи в изучении ASP.NET Core! 🚀**

---

*Этот учебный план создан для изучения ASP.NET Core Web API. Версия: 1.0 | Дата: 2024*
