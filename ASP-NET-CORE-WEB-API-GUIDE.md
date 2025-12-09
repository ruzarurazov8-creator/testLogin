# 🚀 Полное руководство по ASP.NET Core Web API

**Добро пожаловать!** Это руководство поможет вам освоить создание современных Web API на ASP.NET Core от базовых концепций до продвинутых техник.

---

## 1. 📚 Введение и выбор технологии

### Что такое ASP.NET Core Web API?

**ASP.NET Core Web API** — это фреймворк для создания HTTP-сервисов (RESTful API), которые могут использоваться различными клиентами: мобильными приложениями, веб-приложениями, IoT-устройствами и другими сервисами.

**Место в экосистеме .NET:**
- **ASP.NET Core** — кросс-платформенный, высокопроизводительный фреймворк для создания веб-приложений
- **Web API** — специализация ASP.NET Core для создания HTTP-сервисов (без UI)
- Работает на **Linux, Windows, macOS**
- Построен на **Kestrel** — быстром веб-сервере

### Выбор версии: .NET 8 LTS

**Рекомендация: используйте .NET 8** (LTS версия, вышла в ноябре 2023)

**Почему .NET 8?**
- ✅ **LTS (Long-Term Support)** — поддержка до ноября 2026 (3 года)
- ✅ Новейшие возможности C# 12
- ✅ Улучшенная производительность
- ✅ Минимальные API (Minimal APIs) для быстрого прототипирования
- ✅ Нативный AOT (Ahead-of-Time компиляция)

**Цикл поддержки .NET:**
- **LTS версии** (чётные: .NET 6, 8, 10) — 3 года поддержки
- **STS версии** (Standard Term Support, нечётные: .NET 7, 9) — 18 месяцев
- Для продакшн-проектов **всегда выбирайте LTS**

---

## 2. 🛠️ Подготовка окружения

### Необходимые инструменты

1. **.NET 8 SDK** — [загрузить с официального сайта](https://dotnet.microsoft.com/download/dotnet/8.0)
2. **IDE (выберите одно):**
   - **Visual Studio 2022** (Windows/Mac) — полнофункциональная IDE
   - **Visual Studio Code** + расширение C# Dev Kit (кросс-платформенный)
   - **JetBrains Rider** (платный, мощный)
3. **Инструменты тестирования API:**
   - **Postman** или **Insomnia** (GUI)
   - **curl** (командная строка)
   - **Встроенный Swagger UI** (генерируется автоматически)

### Проверка установки

Откройте терминал и выполните:

```bash
dotnet --version
```

Должно вывести версию вида `8.x.x`.

Проверьте доступные шаблоны:

```bash
dotnet new list
```

Вы должны увидеть шаблон `ASP.NET Core Web API` (короткое имя: `webapi`).

Установите Entity Framework Core CLI tools (понадобится позже):

```bash
dotnet tool install --global dotnet-ef
dotnet ef --version
```

---

## 3. 🎯 Модуль 1: От нуля к первому API за 5 минут

### Концепция: Модель MVC в контексте API

В традиционном MVC:
- **Model** — данные
- **View** — HTML-представление
- **Controller** — обработка запросов

**В Web API:**
- **Model** — данные (часто называют DTO — Data Transfer Object)
- **Controller** — обработка HTTP-запросов
- **Action** — метод контроллера (обрабатывает конкретный HTTP-метод и маршрут)
- **Result** — возвращает JSON/XML вместо HTML

**Поток работы:**
```
HTTP-запрос → Маршрутизация → Controller → Action → Обработка → JSON-ответ
```

### Практика: Создаём первый проект

Откройте терминал в пустой папке:

```bash
# Создаём новый проект Web API
dotnet new webapi -n MyFirstApi

# Переходим в папку проекта
cd MyFirstApi

# Запускаем проект
dotnet run
```

Вы увидите сообщение:
```
Now listening on: http://localhost:5000
```

Откройте браузер и перейдите на:
- `http://localhost:5000/swagger` — интерактивная документация (Swagger UI)

### Разбор "скелета" проекта

Давайте посмотрим на ключевые файлы:

#### 📄 `Program.cs` — точка входа

В .NET 6+ используется **минималистичный подход** (Top-Level Statements):

```csharp
var builder = WebApplication.CreateBuilder(args);

// Добавляем сервисы в DI-контейнер
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Настраиваем middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();      // Генерация JSON-схемы API
    app.UseSwaggerUI();    // UI для тестирования
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();      // Подключаем маршрутизацию контроллеров

app.Run();
```

**Ключевые моменты:**
- `builder.Services` — регистрация сервисов (Dependency Injection)
- `app.Use...` — настройка middleware (обработчики запросов)
- `app.MapControllers()` — включает маршрутизацию на основе атрибутов

#### 📄 `Controllers/WeatherForecastController.cs`

Пример контроллера, созданного по умолчанию:

```csharp
[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        // Возвращает массив объектов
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
- `[ApiController]` — автоматическая валидация моделей, обработка ошибок
- `[Route("[controller]")]` — маршрут `/weatherforecast`
- `[HttpGet]` — обрабатывает GET-запросы

### Тестирование

1. **Через браузер:** `http://localhost:5000/weatherforecast`
2. **Через Swagger:** `http://localhost:5000/swagger` → Try it out
3. **Через curl:**
   ```bash
   curl http://localhost:5000/weatherforecast
   ```

**🎉 Поздравляю! Вы создали первый API за 5 минут!**

---

## 4. 🧱 Модуль 2: Строим кирпичики API — Модели, Контроллеры, Маршрутизация

### Концепция: REST и CRUD операции

**REST (Representational State Transfer)** — архитектурный стиль для API:

| HTTP Метод | Операция | Назначение | Пример URL |
|------------|----------|------------|------------|
| GET | Read | Получить данные | `GET /api/products` |
| POST | Create | Создать ресурс | `POST /api/products` |
| PUT | Update | Обновить полностью | `PUT /api/products/5` |
| PATCH | Update | Обновить частично | `PATCH /api/products/5` |
| DELETE | Delete | Удалить ресурс | `DELETE /api/products/5` |

**Модель (DTO)** — класс, описывающий структуру данных:
```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
}
```

### Практика: Создаём ProductsController

#### Шаг 1: Создаём модель

Создайте файл `Models/Product.cs`:

```csharp
namespace MyFirstApi.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
```

#### Шаг 2: Создаём контроллер

Создайте файл `Controllers/ProductsController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Models;

namespace MyFirstApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        // Временное хранилище в памяти
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Description = "Gaming laptop", Price = 1200.00m, Stock = 15 },
            new Product { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 25.50m, Stock = 100 },
            new Product { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 75.00m, Stock = 50 }
        };

        // GET: api/products
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll()
        {
            return Ok(_products);
        }

        // GET: api/products/1
        [HttpGet("{id}")]
        public ActionResult<Product> GetById(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            
            if (product == null)
            {
                return NotFound(new { message = $"Product with ID {id} not found" });
            }
            
            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public ActionResult<Product> Create([FromBody] Product product)
        {
            // Генерируем новый ID
            product.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            
            _products.Add(product);
            
            // Возвращаем 201 Created с заголовком Location
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        // PUT: api/products/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Product updatedProduct)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            
            if (product == null)
            {
                return NotFound();
            }
            
            product.Name = updatedProduct.Name;
            product.Description = updatedProduct.Description;
            product.Price = updatedProduct.Price;
            product.Stock = updatedProduct.Stock;
            
            return NoContent(); // 204 No Content
        }

        // DELETE: api/products/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            
            if (product == null)
            {
                return NotFound();
            }
            
            _products.Remove(product);
            
            return NoContent(); // 204 No Content
        }
    }
}
```

### Разбор маршрутизации

**Атрибут `[Route]`:**
- `[Route("api/[controller]")]` → `/api/products`
- `[controller]` заменяется на имя контроллера без суффикса "Controller"

**Параметры маршрута:**
- `[HttpGet("{id}")]` → `/api/products/5` (id = 5)
- `[HttpGet("{id}/reviews")]` → `/api/products/5/reviews`

**Параметры из тела запроса:**
- `[FromBody]` — читает JSON из тела POST/PUT запроса
- `[FromQuery]` — читает из query string (`?name=value`)
- `[FromRoute]` — читает из URL (по умолчанию для параметров)

### Тестирование через Swagger

1. Запустите проект: `dotnet run`
2. Откройте Swagger: `http://localhost:5000/swagger`
3. Попробуйте каждый метод:
   - `GET /api/products` — получить все продукты
   - `GET /api/products/1` — получить продукт по ID
   - `POST /api/products` — создать новый продукт
   - `PUT /api/products/1` — обновить продукт
   - `DELETE /api/products/1` — удалить продукт

---

## 5. 💾 Модуль 3: Работа с данными — от памяти к базе

### Концепция: Зачем нужна база данных и ORM?

**Проблемы хранения в памяти:**
- ❌ Данные теряются при перезапуске
- ❌ Не масштабируется (ограничено RAM)
- ❌ Нет транзакций и целостности данных

**Решение: использовать базу данных**

**ORM (Object-Relational Mapping)** — технология, которая связывает объекты C# с таблицами БД.

**Entity Framework Core** — официальный ORM от Microsoft:
- ✅ Code-First подход (создаём классы → генерируем БД)
- ✅ LINQ-запросы (пишем C# вместо SQL)
- ✅ Миграции (версионирование схемы БД)
- ✅ Поддержка многих БД (SQL Server, PostgreSQL, MySQL, SQLite)

### Практика: Подключаем SQLite с EF Core

#### Шаг 1: Установка пакетов

```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
```

#### Шаг 2: Создаём DbContext

Создайте файл `Data/AppDbContext.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Models;

namespace MyFirstApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Таблица Products
        public DbSet<Product> Products { get; set; }

        // Настройка моделей (опционально)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Начальные данные (Seeding)
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Description = "Gaming laptop", Price = 1200.00m, Stock = 15 },
                new Product { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 25.50m, Stock = 100 },
                new Product { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 75.00m, Stock = 50 }
            );
        }
    }
}
```

#### Шаг 3: Настройка подключения

Откройте `appsettings.json` и добавьте строку подключения:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=products.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

#### Шаг 4: Регистрация в DI-контейнере

В `Program.cs` добавьте **перед** `var app = builder.Build();`:

```csharp
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Добавляем DbContext в DI
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
// ... остальной код
```

#### Шаг 5: Создание и применение миграции

```bash
# Создаём первую миграцию
dotnet ef migrations add InitialCreate

# Применяем миграцию (создаёт БД)
dotnet ef database update
```

**Что происходит:**
- `migrations add` создаёт файл миграции в папке `Migrations/`
- `database update` выполняет SQL-команды для создания таблиц

#### Шаг 6: Обновляем контроллер для работы с БД

Замените содержимое `ProductsController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;
using MyFirstApi.Models;

namespace MyFirstApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Dependency Injection: получаем DbContext из DI-контейнера
        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }

        // GET: api/products/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await _context.Products.FindAsync(id);
            
            if (product == null)
            {
                return NotFound(new { message = $"Product with ID {id} not found" });
            }
            
            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<Product>> Create([FromBody] Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        // PUT: api/products/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Product updatedProduct)
        {
            if (id != updatedProduct.Id)
            {
                return BadRequest();
            }

            _context.Entry(updatedProduct).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ProductExists(id))
                {
                    return NotFound();
                }
                throw;
            }
            
            return NoContent();
        }

        // DELETE: api/products/1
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

        private async Task<bool> ProductExists(int id)
        {
            return await _context.Products.AnyAsync(e => e.Id == id);
        }
    }
}
```

**Ключевые изменения:**
- ✅ Все методы стали `async` (асинхронные)
- ✅ Используем `await` для работы с БД
- ✅ `_context.Products` — DbSet для работы с таблицей
- ✅ `SaveChangesAsync()` — сохраняет изменения в БД

### Запуск и тестирование

```bash
dotnet run
```

Теперь данные сохраняются в файл `products.db`! Проверьте через Swagger.

---

## 6. 🏗️ Модуль 4: Качество кода и архитектура

### Концепция: Зачем нужны репозитории и слои?

**Проблемы текущего подхода:**
- ❌ Контроллер знает о деталях БД (нарушает Single Responsibility)
- ❌ Тяжело тестировать (нужна реальная БД)
- ❌ Тяжело менять источник данных (с SQLite на PostgreSQL)

**Решение: Repository Pattern**

**Архитектура в 3 слоя:**
```
Controller (API слой)
    ↓
Repository/Service (бизнес-логика)
    ↓
DbContext (доступ к данным)
```

**Dependency Injection (DI)** — паттерн, где зависимости передаются извне:
- ✅ Слабое связывание (loose coupling)
- ✅ Легко тестировать (можем подставить заглушки)
- ✅ Легко менять реализацию

### Практика: Создаём репозиторий

#### Шаг 1: Создаём интерфейс

Создайте файл `Repositories/IProductRepository.cs`:

```csharp
using MyFirstApi.Models;

namespace MyFirstApi.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(Product product);
        Task<bool> UpdateAsync(Product product);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
```

**Зачем интерфейс?**
- ✅ Контроллер зависит от абстракции (не от конкретной реализации)
- ✅ Легко создать тестовую заглушку (`FakeProductRepository`)
- ✅ Можем заменить реализацию без изменения контроллера

#### Шаг 2: Создаём реализацию

Создайте файл `Repositories/ProductRepository.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;
using MyFirstApi.Models;

namespace MyFirstApi.Repositories
{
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

        public async Task<bool> UpdateAsync(Product product)
        {
            _context.Entry(product).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ExistsAsync(product.Id))
                {
                    return false;
                }
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            
            if (product == null)
            {
                return false;
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Products.AnyAsync(e => e.Id == id);
        }
    }
}
```

#### Шаг 3: Регистрация в DI-контейнере

В `Program.cs` добавьте:

```csharp
using MyFirstApi.Repositories;

// ... после builder.Services.AddDbContext

builder.Services.AddScoped<IProductRepository, ProductRepository>();
```

**Время жизни сервисов:**
- `AddScoped` — создаётся один раз на HTTP-запрос (подходит для репозиториев)
- `AddTransient` — создаётся каждый раз при запросе
- `AddSingleton` — создаётся один раз на всё приложение

#### Шаг 4: Обновляем контроллер

Замените конструктор и методы в `ProductsController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Models;
using MyFirstApi.Repositories;

namespace MyFirstApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _repository;

        public ProductsController(IProductRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            var products = await _repository.GetAllAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            
            if (product == null)
            {
                return NotFound(new { message = $"Product with ID {id} not found" });
            }
            
            return Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult<Product>> Create([FromBody] Product product)
        {
            var created = await _repository.CreateAsync(product);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Product product)
        {
            if (id != product.Id)
            {
                return BadRequest();
            }

            var updated = await _repository.UpdateAsync(product);
            
            if (!updated)
            {
                return NotFound();
            }
            
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            
            if (!deleted)
            {
                return NotFound();
            }
            
            return NoContent();
        }
    }
}
```

**Результат:**
- ✅ Контроллер стал проще (только маршрутизация)
- ✅ Логика БД инкапсулирована в репозитории
- ✅ Легко тестировать (можем создать `FakeProductRepository`)

---

## 7. ✅ Модуль 5: Валидация, обработка ошибок и документация

### Концепция: Защита API от некорректных данных

**Проблемы без валидации:**
- ❌ Можно создать продукт с пустым именем
- ❌ Можно установить отрицательную цену
- ❌ Пользователь получает неинформативные ошибки

**Решения:**
1. **Валидация на уровне модели** (Data Annotations)
2. **Проверка ModelState** в контроллере
3. **Централизованная обработка ошибок** (Middleware)

### Практика: Добавляем валидацию

#### Шаг 1: Атрибуты валидации на модели

Обновите `Models/Product.cs`:

```csharp
using System.ComponentModel.DataAnnotations;

namespace MyFirstApi.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, 999999.99, ErrorMessage = "Price must be between 0.01 and 999999.99")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative")]
        public int Stock { get; set; }
    }
}
```

**Популярные атрибуты:**
- `[Required]` — поле обязательно
- `[StringLength]` — ограничение длины строки
- `[Range]` — диапазон чисел
- `[EmailAddress]` — проверка email
- `[RegularExpression]` — проверка regex
- `[Compare]` — сравнение двух полей (например, пароль и подтверждение)

#### Шаг 2: Проверка ModelState в контроллере

`[ApiController]` автоматически проверяет `ModelState` и возвращает `400 Bad Request`.

Но если нужен кастомный ответ, можно явно проверить:

```csharp
[HttpPost]
public async Task<ActionResult<Product>> Create([FromBody] Product product)
{
    // Явная проверка (опционально, [ApiController] делает это автоматически)
    if (!ModelState.IsValid)
    {
        return BadRequest(ModelState);
    }

    var created = await _repository.CreateAsync(product);
    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
}
```

**Тестируем:**
Отправьте POST с пустым Name:
```json
{
  "name": "",
  "price": 10.0,
  "stock": 5
}
```

Ответ:
```json
{
  "errors": {
    "Name": ["Name is required"]
  },
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400
}
```

### Обработка глобальных ошибок

#### Вариант 1: Встроенный обработчик исключений

В `Program.cs`:

```csharp
var app = builder.Build();

// Для Development — детальные ошибки
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    // Для Production — скрываем детали
    app.UseExceptionHandler("/error");
}

app.UseSwagger();
app.UseSwaggerUI();

// ... остальной код
```

Создайте контроллер для обработки ошибок `Controllers/ErrorController.cs`:

```csharp
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MyFirstApi.Controllers
{
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = true)] // Скрываем из Swagger
    public class ErrorController : ControllerBase
    {
        [Route("/error")]
        public IActionResult HandleError()
        {
            var context = HttpContext.Features.Get<IExceptionHandlerFeature>();
            var exception = context?.Error;

            // Логируйте ошибку здесь
            
            return Problem(
                title: "An error occurred",
                statusCode: 500,
                detail: exception?.Message
            );
        }
    }
}
```

#### Вариант 2: Кастомный Middleware

Создайте файл `Middleware/ErrorHandlingMiddleware.cs`:

```csharp
using System.Net;
using System.Text.Json;

namespace MyFirstApi.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
                _logger.LogError(ex, "An unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new
            {
                error = new
                {
                    message = "An internal server error occurred",
                    detail = exception.Message // В Production не показывайте
                }
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
```

Регистрируем в `Program.cs`:

```csharp
using MyFirstApi.Middleware;

var app = builder.Build();

// Добавляем middleware первым (чтобы перехватывал все ошибки)
app.UseMiddleware<ErrorHandlingMiddleware>();

// ... остальной код
```

### Документация с Swagger

Swagger автоматически генерируется, но можно улучшить:

#### Шаг 1: Включаем XML-комментарии

В `.csproj` добавьте:

```xml
<PropertyGroup>
  <GenerateDocumentationFile>true</GenerateDocumentationFile>
  <NoWarn>$(NoWarn);1591</NoWarn>
</PropertyGroup>
```

#### Шаг 2: Настраиваем Swagger в Program.cs

```csharp
using System.Reflection;

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Products API",
        Version = "v1",
        Description = "API для управления продуктами",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Your Name",
            Email = "your.email@example.com"
        }
    });

    // Подключаем XML-комментарии
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});
```

#### Шаг 3: Добавляем XML-комментарии к методам

В контроллере:

```csharp
/// <summary>
/// Получить все продукты
/// </summary>
/// <returns>Список всех продуктов</returns>
[HttpGet]
[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Product>))]
public async Task<ActionResult<IEnumerable<Product>>> GetAll()
{
    var products = await _repository.GetAllAsync();
    return Ok(products);
}

/// <summary>
/// Получить продукт по ID
/// </summary>
/// <param name="id">ID продукта</param>
/// <returns>Продукт или 404</returns>
[HttpGet("{id}")]
[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Product))]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<ActionResult<Product>> GetById(int id)
{
    var product = await _repository.GetByIdAsync(id);
    
    if (product == null)
    {
        return NotFound(new { message = $"Product with ID {id} not found" });
    }
    
    return Ok(product);
}

/// <summary>
/// Создать новый продукт
/// </summary>
/// <param name="product">Данные продукта</param>
/// <returns>Созданный продукт</returns>
[HttpPost]
[ProducesResponseType(StatusCodes.Status201Created, Type = typeof(Product))]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
public async Task<ActionResult<Product>> Create([FromBody] Product product)
{
    var created = await _repository.CreateAsync(product);
    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
}
```

**Теперь Swagger показывает:**
- ✅ Описания методов
- ✅ Возможные коды ответов
- ✅ Схемы моделей

---

## 8. 🚀 План самостоятельного развития

Поздравляю! Вы освоили основы создания Web API. Теперь можно двигаться дальше:

### Следующие темы для изучения:

#### 1. **Аутентификация и авторизация**
- **JWT (JSON Web Tokens)** — токены для идентификации пользователей
- **Identity Framework** — готовая система управления пользователями
- **OAuth 2.0 / OpenID Connect** — интеграция с внешними провайдерами (Google, Facebook)
- **Role-based и Policy-based авторизация** — ограничение доступа к эндпоинтам

```csharp
[Authorize(Roles = "Admin")]
[HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id) { ... }
```

#### 2. **Логирование и мониторинг**
- **Serilog** — структурированное логирование
- **Application Insights** — мониторинг производительности (Azure)
- **ELK Stack** — Elasticsearch, Logstash, Kibana
- **OpenTelemetry** — распределённая трассировка

#### 3. **Кэширование**
- **In-Memory Cache** — кэш в памяти приложения
- **Distributed Cache** — Redis, Memcached
- **Response Caching** — кэширование HTTP-ответов

```csharp
[ResponseCache(Duration = 60)]
[HttpGet]
public async Task<ActionResult<IEnumerable<Product>>> GetAll() { ... }
```

#### 4. **Тестирование**
- **xUnit** — фреймворк для unit-тестов
- **Moq** — создание mock-объектов
- **Integration Tests** — тестирование API с реальной БД
- **TestServer** — встроенный тестовый сервер

```csharp
[Fact]
public async Task GetById_ReturnsProduct_WhenProductExists()
{
    // Arrange, Act, Assert
}
```

#### 5. **Продвинутые архитектурные паттерны**
- **Clean Architecture** — разделение на слои (Domain, Application, Infrastructure)
- **CQRS (Command Query Responsibility Segregation)** — разделение команд и запросов
- **MediatR** — библиотека для реализации CQRS
- **Domain-Driven Design (DDD)** — проектирование сложных бизнес-моделей

#### 6. **Производительность и масштабирование**
- **Асинхронное программирование** — глубокое понимание async/await
- **Pagination** — постраничная выдача больших списков
- **Rate Limiting** — ограничение частоты запросов
- **Load Balancing** — распределение нагрузки

```csharp
[HttpGet]
public async Task<ActionResult<IEnumerable<Product>>> GetAll(
    [FromQuery] int page = 1, 
    [FromQuery] int pageSize = 10)
{
    var products = await _repository.GetPagedAsync(page, pageSize);
    return Ok(products);
}
```

#### 7. **Контейнеризация и развертывание**
- **Docker** — контейнеризация приложения
- **Docker Compose** — оркестрация нескольких контейнеров
- **Kubernetes** — оркестрация в production
- **CI/CD** — GitHub Actions, Azure DevOps

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["MyFirstApi.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MyFirstApi.dll"]
```

#### 8. **Облачные платформы**
- **Azure App Service** — хостинг для Web API
- **AWS Lambda** — serverless функции
- **Azure Functions** — serverless на .NET
- **API Gateway** — управление API (AWS API Gateway, Azure API Management)

#### 9. **Дополнительные возможности API**
- **GraphQL** — альтернатива REST (HotChocolate)
- **gRPC** — высокопроизводительный RPC
- **SignalR** — real-time коммуникация (WebSockets)
- **Versioning** — версионирование API (`/api/v1/products`, `/api/v2/products`)

```csharp
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});
```

#### 10. **Безопасность**
- **HTTPS** — настройка сертификатов
- **CORS (Cross-Origin Resource Sharing)** — политики доступа
- **OWASP Top 10** — защита от уязвимостей
- **Data Protection API** — шифрование данных

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", builder =>
    {
        builder.WithOrigins("http://localhost:3000")
               .AllowAnyHeader()
               .AllowAnyMethod();
    });
});
```

---

## 📚 Рекомендуемые ресурсы

### Официальная документация:
- [ASP.NET Core Docs](https://learn.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core Docs](https://learn.microsoft.com/en-us/ef/core/)
- [C# Language Reference](https://learn.microsoft.com/en-us/dotnet/csharp/)

### Книги:
- "Pro ASP.NET Core 6" — Adam Freeman
- "C# 12 and .NET 8 – Modern Cross-Platform Development" — Mark J. Price
- "Clean Architecture" — Robert C. Martin

### YouTube-каналы:
- **IAmTimCorey** — отличные туториалы по C# и .NET
- **Nick Chapsas** — продвинутые техники и best practices
- **Claudio Bernasconi** — ASP.NET Core туториалы

### Практика:
- Создайте свой проект (Todo API, Blog API, E-commerce API)
- Участвуйте в Open Source проектах на GitHub
- Решайте задачи на LeetCode / HackerRank

---

## 🎯 Итоги

Вы прошли путь от создания первого API до построения продуманной архитектуры:

✅ **Модуль 1:** Создали первый проект за 5 минут  
✅ **Модуль 2:** Освоили модели, контроллеры, маршрутизацию  
✅ **Модуль 3:** Подключили базу данных с Entity Framework Core  
✅ **Модуль 4:** Применили Repository Pattern и Dependency Injection  
✅ **Модуль 5:** Добавили валидацию, обработку ошибок, документацию  

**Ключевые принципы, которые вы усвоили:**

1. **Separation of Concerns** — разделяйте ответственность (контроллеры, репозитории, модели)
2. **Dependency Injection** — зависимости передаются извне, не создаются внутри
3. **Async/Await** — всегда используйте асинхронность для I/O операций
4. **Validation** — проверяйте данные на входе
5. **Error Handling** — обрабатывайте ошибки централизованно

**Следующий шаг:** Выберите тему из плана развития и создайте свой проект! Лучший способ учиться — практиковаться.

Удачи в изучении ASP.NET Core! 🚀
