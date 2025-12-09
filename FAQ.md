# ❓ FAQ - Часто задаваемые вопросы

Ответы на типичные вопросы при изучении ASP.NET Core Web API.

---

## 📚 Общие вопросы

### В чём разница между .NET, .NET Core и .NET Framework?

- **.NET Framework** (до 4.8) - старая версия, только для Windows
- **.NET Core** (1.0-3.1) - кросс-платформенная версия (устаревшее название)
- **.NET** (5+) - современная версия, объединение всего (кросс-платформенная)

**Простое правило:** Используйте последнюю версию **.NET** (сейчас это **.NET 8**).

### Что выбрать: .NET 8 или .NET 9?

- **.NET 8** - LTS (Long-Term Support), поддержка до ноября 2026 ✅
- **.NET 9** - STS (Standard Term Support), поддержка 18 месяцев

**Рекомендация:** Для обучения и продакшн используйте **.NET 8** (LTS).

### В чём разница между ASP.NET Core MVC и Web API?

- **MVC** - для создания веб-приложений с HTML (есть Views)
- **Web API** - для создания HTTP-сервисов (только JSON/XML, без Views)

**Технически:** Оба используют одни и те же контроллеры, но Web API не нужен View Engine.

### Что такое Minimal APIs?

**Minimal APIs** - упрощённый синтаксис для создания API без контроллеров:

```csharp
// Традиционный подход (Controllers)
[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new [] { "Product 1" });
}

// Minimal API (без контроллеров)
app.MapGet("/api/products", () => new [] { "Product 1" });
```

**Когда использовать:**
- Minimal APIs - для простых API, микросервисов
- Controllers - для сложных API с множеством эндпоинтов

---

## 🏗️ Архитектура

### Нужен ли мне Repository Pattern?

**Да, если:**
- Проект будет расти (больше 5-10 эндпоинтов)
- Нужна тестируемость
- Хотите изолировать логику БД

**Нет, если:**
- Очень простой API (1-3 эндпоинта)
- Прототип или учебный проект

**Альтернативы:**
- **Direct DbContext в контроллерах** - для простых проектов
- **CQRS + MediatR** - для сложных проектов

### В чём разница между Service и Repository?

- **Repository** - работа с данными (CRUD операции с БД)
- **Service** - бизнес-логика (правила, валидация, вычисления)

```csharp
// Repository - только БД
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(Product product);
}

// Service - бизнес-логика
public class ProductService
{
    private readonly IProductRepository _repository;
    
    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        // Бизнес-логика: проверка, расчёты
        if (await _repository.ExistsByNameAsync(dto.Name))
            throw new ConflictException("Product already exists");
        
        var product = new Product { /* маппинг */ };
        await _repository.CreateAsync(product);
        
        // Дополнительная логика: отправка email, логирование
        await _emailService.SendNotificationAsync();
        
        return MapToDto(product);
    }
}
```

### Когда использовать DTO вместо Entity?

**Всегда используйте DTO для API!**

**Причины:**
1. **Безопасность** - не раскрываете внутреннюю структуру БД
2. **Гибкость** - можете менять БД без изменения API
3. **Производительность** - можете возвращать только нужные поля

```csharp
// ❌ Плохо: возвращаем Entity напрямую
[HttpGet("{id}")]
public async Task<ActionResult<User>> GetById(int id)
{
    return await _context.Users.FindAsync(id);
    // Проблема: возвращаем PasswordHash и другие приватные поля!
}

// ✅ Хорошо: возвращаем DTO
[HttpGet("{id}")]
public async Task<ActionResult<UserDto>> GetById(int id)
{
    var user = await _context.Users.FindAsync(id);
    return new UserDto(user.Id, user.Name, user.Email);
    // Безопасно: PasswordHash не утекает
}
```

---

## 🗄️ Entity Framework Core

### В чём разница между SaveChanges() и SaveChangesAsync()?

- **SaveChanges()** - синхронный (блокирует поток)
- **SaveChangesAsync()** - асинхронный (не блокирует)

**Всегда используйте async версию в Web API!**

```csharp
// ❌ Плохо
public void Create(Product product)
{
    _context.Products.Add(product);
    _context.SaveChanges(); // Блокирует поток!
}

// ✅ Хорошо
public async Task CreateAsync(Product product)
{
    _context.Products.Add(product);
    await _context.SaveChangesAsync(); // Не блокирует
}
```

### Когда вызывать SaveChangesAsync()?

**После всех изменений в одной логической операции:**

```csharp
// ✅ Правильно: один SaveChanges после всех изменений
public async Task CreateOrderAsync(Order order)
{
    _context.Orders.Add(order);
    _context.OrderItems.AddRange(order.Items);
    
    foreach (var item in order.Items)
    {
        var product = await _context.Products.FindAsync(item.ProductId);
        product.Stock -= item.Quantity;
    }
    
    await _context.SaveChangesAsync(); // Один раз в конце
}

// ❌ Неправильно: multiple SaveChanges
public async Task CreateOrderAsync(Order order)
{
    _context.Orders.Add(order);
    await _context.SaveChangesAsync(); // 1
    
    _context.OrderItems.AddRange(order.Items);
    await _context.SaveChangesAsync(); // 2
    
    // Проблема: если ошибка на шаге 2, заказ уже создан!
}
```

### Что такое миграции и зачем они нужны?

**Миграции** - это версионирование схемы базы данных.

**Workflow:**
1. Создаёте/изменяете Entity класс
2. Создаёте миграцию: `dotnet ef migrations add MyChanges`
3. Применяете к БД: `dotnet ef database update`

**Зачем:**
- ✅ История изменений БД
- ✅ Можно откатить изменения
- ✅ Работает в команде (все делают одинаковые изменения БД)

### В чём разница между Add() и Attach()?

```csharp
// Add() - для новых сущностей (будет INSERT)
var product = new Product { Name = "New" };
_context.Products.Add(product);
await _context.SaveChangesAsync(); // INSERT INTO Products

// Attach() - для существующих сущностей (будет UPDATE)
var product = new Product { Id = 5, Name = "Updated" };
_context.Products.Attach(product);
_context.Entry(product).State = EntityState.Modified;
await _context.SaveChangesAsync(); // UPDATE Products WHERE Id = 5
```

### Что такое N+1 проблема?

**Проблема:** Выполняется N дополнительных запросов к БД.

```csharp
// ❌ N+1 проблема
var products = await _context.Products.ToListAsync(); // 1 запрос

foreach (var product in products) // N запросов!
{
    var category = await _context.Categories.FindAsync(product.CategoryId);
    Console.WriteLine(category.Name);
}
// Итого: 1 + N запросов (если 100 продуктов = 101 запрос)

// ✅ Решение: Eager Loading
var products = await _context.Products
    .Include(p => p.Category) // Загружаем сразу
    .ToListAsync(); // 1 запрос с JOIN

foreach (var product in products)
{
    Console.WriteLine(product.Category.Name); // Данные уже загружены
}
// Итого: 1 запрос
```

---

## 🔧 Dependency Injection

### В чём разница между AddScoped, AddTransient, AddSingleton?

```csharp
// AddTransient - создаётся каждый раз при запросе
builder.Services.AddTransient<IMyService, MyService>();
// Запрос 1: создаёт экземпляр A
// Запрос 2: создаёт экземпляр B
// Внутри одного запроса: каждый раз новый экземпляр

// AddScoped - один экземпляр на HTTP-запрос
builder.Services.AddScoped<IMyService, MyService>();
// Запрос 1: создаёт экземпляр A, использует его везде в этом запросе
// Запрос 2: создаёт новый экземпляр B

// AddSingleton - один экземпляр на всё приложение
builder.Services.AddSingleton<IMyService, MyService>();
// Запрос 1: создаёт экземпляр A
// Запрос 2: использует тот же экземпляр A
// Все запросы используют один и тот же экземпляр
```

**Когда что использовать:**
- **Transient:** Легковесные, stateless сервисы
- **Scoped:** Репозитории, DbContext (по умолчанию)
- **Singleton:** Кэш, конфигурация, логгеры

**⚠️ Важно:** DbContext всегда Scoped, никогда Singleton!

### Как внедрить зависимость в контроллер?

```csharp
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;
    private readonly ILogger<ProductsController> _logger;
    
    // Constructor Injection (рекомендуется)
    public ProductsController(
        IProductService service,
        ILogger<ProductsController> logger)
    {
        _service = service;
        _logger = logger;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _service.GetAllAsync();
        return Ok(products);
    }
}
```

---

## 🚀 API Design

### Какие HTTP методы использовать?

| Метод | Операция | Идемпотентность | Тело запроса |
|-------|----------|-----------------|--------------|
| GET | Чтение | Да | Нет |
| POST | Создание | Нет | Да |
| PUT | Полное обновление | Да | Да |
| PATCH | Частичное обновление | Нет | Да |
| DELETE | Удаление | Да | Нет |

**Идемпотентность** = повторный вызов даёт тот же результат.

### Какие HTTP коды возвращать?

**2xx - Успех:**
- `200 OK` - успешный GET, PUT, PATCH
- `201 Created` - успешный POST
- `204 No Content` - успешный DELETE, PUT (без тела ответа)

**4xx - Ошибка клиента:**
- `400 Bad Request` - невалидные данные
- `401 Unauthorized` - не авторизован
- `403 Forbidden` - нет прав доступа
- `404 Not Found` - ресурс не найден
- `409 Conflict` - конфликт (например, дубликат)

**5xx - Ошибка сервера:**
- `500 Internal Server Error` - ошибка на сервере

### Как правильно именовать эндпоинты?

**✅ REST Best Practices:**

```
GET    /api/products           - получить список
GET    /api/products/5         - получить один
POST   /api/products           - создать
PUT    /api/products/5         - обновить полностью
PATCH  /api/products/5         - обновить частично
DELETE /api/products/5         - удалить

GET    /api/products/5/reviews - получить отзывы продукта
POST   /api/products/5/reviews - добавить отзыв
```

**❌ Плохие примеры:**

```
GET /api/getProducts          ❌ Глагол в URL
POST /api/products/create     ❌ Действие в URL
GET /api/products/delete/5    ❌ DELETE в GET
```

**Правила:**
1. Используйте существительные во множественном числе
2. Не используйте глаголы в URL
3. Используйте HTTP методы для действий
4. Используйте вложенность для связей

---

## 🔒 Безопасность

### Как защитить API?

**1. Аутентификация (кто ты?):**
```csharp
// JWT Bearer Token
[Authorize]
[HttpGet]
public IActionResult GetSecureData() { }
```

**2. Авторизация (что ты можешь?):**
```csharp
[Authorize(Roles = "Admin")]
[HttpDelete("{id}")]
public IActionResult Delete(int id) { }
```

**3. Валидация:**
```csharp
[ApiController] // Автоматическая валидация ModelState
public class ProductsController : ControllerBase { }
```

**4. HTTPS:**
```csharp
app.UseHttpsRedirection();
```

**5. CORS (правильно настроенный):**
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("MyPolicy", builder =>
        builder.WithOrigins("https://myapp.com"));
});
```

### Где хранить секреты (пароли, API ключи)?

**❌ Никогда:**
- В коде
- В appsettings.json (если в Git)

**✅ Правильно:**

**Development:**
```bash
# User Secrets (локально, не в Git)
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Server=..."
```

**Production:**
- Переменные окружения
- Azure Key Vault
- AWS Secrets Manager
- Docker secrets

---

## 🐛 Отладка и тестирование

### Как тестировать API?

**1. Через Swagger UI:**
- Запустите проект
- Откройте `/swagger`
- Нажмите "Try it out"

**2. Через Postman/Insomnia:**
- Создайте коллекцию запросов
- Сохраните для повторного использования

**3. Через curl:**
```bash
# GET
curl http://localhost:5000/api/products

# POST
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Laptop","price":1200}'
```

**4. Автоматические тесты:**
```csharp
[Fact]
public async Task GetAll_ReturnsOkResult()
{
    var result = await _controller.GetAll();
    Assert.IsType<OkObjectResult>(result.Result);
}
```

### Как логировать в ASP.NET Core?

```csharp
public class ProductsController : ControllerBase
{
    private readonly ILogger<ProductsController> _logger;
    
    public ProductsController(ILogger<ProductsController> logger)
    {
        _logger = logger;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Getting all products");
        
        try
        {
            var products = await _service.GetAllAsync();
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting products");
            throw;
        }
    }
}
```

**Уровни логирования:**
- `Trace` - самые детальные
- `Debug` - отладка
- `Information` - информация
- `Warning` - предупреждения
- `Error` - ошибки
- `Critical` - критические ошибки

---

## 🚢 Deployment

### Как задеплоить API?

**1. Azure App Service:**
```bash
# Опубликовать
dotnet publish -c Release -o ./publish

# Задеплоить через VS Code или Azure CLI
az webapp up --name myapi --resource-group mygroup
```

**2. Docker:**
```bash
# Собрать образ
docker build -t myapi:latest .

# Запустить контейнер
docker run -d -p 80:80 myapi:latest
```

**3. Linux Server (ручной деплой):**
```bash
# Опубликовать
dotnet publish -c Release

# Скопировать на сервер
scp -r ./bin/Release/net8.0/publish/* user@server:/var/www/myapi

# На сервере: запустить через systemd
sudo systemctl start myapi
```

### Как использовать переменные окружения в Production?

**appsettings.json** (по умолчанию):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "placeholder"
  }
}
```

**Environment Variable** (переопределяет appsettings):
```bash
# Linux/Mac
export ConnectionStrings__DefaultConnection="Server=prod;..."

# Windows
set ConnectionStrings__DefaultConnection=Server=prod;...

# Docker
docker run -e ConnectionStrings__DefaultConnection="Server=..." myapi
```

**Примечание:** Используйте `__` (двойное подчёркивание) для вложенности.

---

## 💡 Производительность

### Почему мой API медленный?

**Частые причины:**

1. **N+1 запросы к БД:**
   ```csharp
   // ❌ Плохо
   var products = await _context.Products.ToListAsync();
   foreach (var p in products) {
       p.Category = await _context.Categories.FindAsync(p.CategoryId); // N запросов
   }
   
   // ✅ Хорошо
   var products = await _context.Products
       .Include(p => p.Category) // 1 запрос
       .ToListAsync();
   ```

2. **Отсутствие пагинации:**
   ```csharp
   // ❌ Плохо: возвращаем 10000 записей
   return await _context.Products.ToListAsync();
   
   // ✅ Хорошо: возвращаем страницами
   return await _context.Products
       .Skip((page - 1) * pageSize)
       .Take(pageSize)
       .ToListAsync();
   ```

3. **Синхронные вызовы:**
   ```csharp
   // ❌ Плохо
   var products = _context.Products.ToList(); // Блокирует поток
   
   // ✅ Хорошо
   var products = await _context.Products.ToListAsync(); // Не блокирует
   ```

4. **Нет кэширования:**
   ```csharp
   // Добавьте кэш для редко меняющихся данных
   [ResponseCache(Duration = 60)]
   [HttpGet("categories")]
   public async Task<IActionResult> GetCategories() { }
   ```

---

## 🎓 Обучение

### С чего начать изучение?

**Путь новичка:**
1. ✅ Основы C# (классы, LINQ, async/await)
2. ✅ HTTP и REST принципы
3. ✅ [Быстрый старт](./examples/QUICK-START.md) - создайте первый API
4. ✅ [Основное руководство](./ASP-NET-CORE-WEB-API-GUIDE.md) - модули 1-5
5. ✅ [Упражнения](./EXERCISES.md) - практика
6. ✅ Создайте свой проект

### Сколько времени займёт обучение?

**Минимум (основы):** 2-3 недели  
**Рекомендуемо (production-ready):** 1-2 месяца  
**Профессионал:** 6-12 месяцев + практика  

### Какие ресурсы использовать?

См. [LEARNING-RESOURCES.md](./LEARNING-RESOURCES.md)

**Топ-3 для начинающих:**
1. [Microsoft Learn](https://learn.microsoft.com/aspnet/core) - бесплатно
2. [IAmTimCorey на YouTube](https://www.youtube.com/@IAmTimCorey) - туториалы
3. Книга "Pro ASP.NET Core 6" (Adam Freeman)

---

## 🆘 Куда обратиться за помощью?

**Если застряли:**

1. **Stack Overflow:** [asp.net-core тег](https://stackoverflow.com/questions/tagged/asp.net-core)
2. **Reddit:** [r/dotnet](https://www.reddit.com/r/dotnet/), [r/csharp](https://www.reddit.com/r/csharp/)
3. **Discord:** [C# Community](https://discord.gg/csharp)
4. **Telegram:** [DotNet Chat (RU)](https://t.me/DotNetRuChat)
5. **Microsoft Q&A:** [ASP.NET Core](https://learn.microsoft.com/answers/topics/dotnet-aspnetcore.html)

**Перед вопросом:**
- ✅ Погуглите ошибку
- ✅ Проверьте официальную документацию
- ✅ Приготовьте минимальный пример, воспроизводящий проблему
- ✅ Покажите, что уже пробовали

---

## 📝 Не нашли ответ?

Если вашего вопроса нет в FAQ:
1. Проверьте [основное руководство](./ASP-NET-CORE-WEB-API-GUIDE.md)
2. Посмотрите [примеры кода](./examples/)
3. Спросите в сообществе (ссылки выше)

---

**Удачи в изучении ASP.NET Core Web API! 🚀**
