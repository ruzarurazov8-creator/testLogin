# 🌟 Best Practices для ASP.NET Core Web API

Собрание лучших практик, паттернов и рекомендаций для разработки профессиональных Web API.

---

## 📋 Содержание

1. [Структура проекта](#структура-проекта)
2. [Контроллеры и маршрутизация](#контроллеры-и-маршрутизация)
3. [Модели данных](#модели-данных)
4. [Работа с базой данных](#работа-с-базой-данных)
5. [Валидация](#валидация)
6. [Обработка ошибок](#обработка-ошибок)
7. [Безопасность](#безопасность)
8. [Производительность](#производительность)
9. [Тестирование](#тестирование)
10. [Документация](#документация)

---

## 🏗️ Структура проекта

### ✅ Рекомендуемая структура

```
MyApi/
├── Controllers/           # API эндпоинты
├── Models/               # Entity классы (БД)
├── DTOs/                 # Data Transfer Objects
├── Repositories/         # Логика работы с данными
│   ├── Interfaces/
│   └── Implementations/
├── Services/             # Бизнес-логика
├── Data/                 # DbContext, Migrations
├── Middleware/           # Кастомные middleware
├── Validators/           # FluentValidation валидаторы
├── Extensions/           # Extension методы
├── Exceptions/           # Кастомные исключения
└── Program.cs            # Точка входа

```

### ❌ Антипаттерны

```
❌ Всё в одной папке
❌ Смешивание Entity и DTO в одной папке
❌ Контроллеры с бизнес-логикой
❌ 5000+ строк кода в одном файле
```

---

## 🎮 Контроллеры и маршрутизация

### ✅ DO: Правильное именование

```csharp
// ✅ Хорошо: множественное число + Controller
[Route("api/[controller]")]
public class ProductsController : ControllerBase { }

// ✅ Или явно указывайте маршрут
[Route("api/products")]
public class ProductController : ControllerBase { }
```

### ✅ DO: Правильные HTTP методы и коды ответа

```csharp
[HttpGet]
[ProducesResponseType(StatusCodes.Status200OK)]
public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
{
    var products = await _service.GetAllAsync();
    return Ok(products); // 200 OK
}

[HttpGet("{id}")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<ActionResult<ProductDto>> GetById(int id)
{
    var product = await _service.GetByIdAsync(id);
    
    if (product == null)
        return NotFound(); // 404 Not Found
    
    return Ok(product);
}

[HttpPost]
[ProducesResponseType(StatusCodes.Status201Created)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductDto dto)
{
    var product = await _service.CreateAsync(dto);
    
    return CreatedAtAction(
        nameof(GetById), 
        new { id = product.Id }, 
        product
    ); // 201 Created с Location header
}

[HttpPut("{id}")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
{
    var success = await _service.UpdateAsync(id, dto);
    
    if (!success)
        return NotFound();
    
    return NoContent(); // 204 No Content
}

[HttpDelete("{id}")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<IActionResult> Delete(int id)
{
    var success = await _service.DeleteAsync(id);
    
    if (!success)
        return NotFound();
    
    return NoContent();
}
```

### ❌ DON'T: Неправильные HTTP методы

```csharp
// ❌ Плохо: использование GET для операций изменения
[HttpGet("delete/{id}")]
public async Task<IActionResult> Delete(int id) { }

// ❌ Плохо: возврат 200 OK вместо 201 Created
[HttpPost]
public async Task<IActionResult> Create(Product product)
{
    await _service.CreateAsync(product);
    return Ok(); // Должен быть CreatedAtAction
}
```

### ✅ DO: Версионирование API

```csharp
// Через маршрут
[Route("api/v1/[controller]")]
public class ProductsV1Controller : ControllerBase { }

[Route("api/v2/[controller]")]
public class ProductsV2Controller : ControllerBase { }

// Или через NuGet пакет Microsoft.AspNetCore.Mvc.Versioning
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/products")]
public class ProductsController : ControllerBase { }
```

---

## 📦 Модели данных

### ✅ DO: Разделяйте Entity и DTO

```csharp
// Models/Product.cs - Entity (БД)
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Навигационные свойства
    public int CategoryId { get; set; }
    public Category Category { get; set; }
}

// DTOs/ProductDto.cs - Для API
public record ProductDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    string CategoryName
);

// DTOs/CreateProductDto.cs - Для создания
public record CreateProductDto(
    string Name,
    string Description,
    decimal Price,
    int CategoryId
);

// DTOs/UpdateProductDto.cs - Для обновления
public record UpdateProductDto(
    string Name,
    string Description,
    decimal Price,
    int CategoryId
);
```

**Почему:**
- ✅ Entity может содержать служебные поля (CreatedAt, UpdatedAt)
- ✅ DTO скрывает внутреннюю структуру БД
- ✅ Легче менять API без изменения БД
- ✅ Безопасность (не раскрываем все поля)

### ✅ DO: Используйте records для DTO (C# 9+)

```csharp
// ✅ Хорошо: record (immutable, краткая запись)
public record ProductDto(int Id, string Name, decimal Price);

// Вместо
public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
}
```

### ✅ DO: Используйте AutoMapper для маппинга

```bash
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection
```

```csharp
// MappingProfile.cs
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));
        
        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();
    }
}

// Program.cs
builder.Services.AddAutoMapper(typeof(Program));

// В сервисе
private readonly IMapper _mapper;

public async Task<ProductDto> GetByIdAsync(int id)
{
    var product = await _repository.GetByIdAsync(id);
    return _mapper.Map<ProductDto>(product);
}
```

---

## 🗄️ Работа с базой данных

### ✅ DO: Используйте асинхронные методы

```csharp
// ✅ Хорошо
public async Task<List<Product>> GetAllAsync()
{
    return await _context.Products.ToListAsync();
}

// ❌ Плохо
public List<Product> GetAll()
{
    return _context.Products.ToList(); // Блокирует поток
}
```

### ✅ DO: Используйте AsNoTracking для read-only запросов

```csharp
// ✅ Хорошо: быстрее для read-only
public async Task<List<ProductDto>> GetAllAsync()
{
    return await _context.Products
        .AsNoTracking()
        .Select(p => new ProductDto(p.Id, p.Name, p.Price))
        .ToListAsync();
}

// Используйте tracking только когда нужно обновлять
public async Task<Product?> GetByIdForUpdateAsync(int id)
{
    return await _context.Products.FindAsync(id); // С tracking
}
```

### ✅ DO: Избегайте N+1 проблемы

```csharp
// ❌ Плохо: N+1 запросов
public async Task<List<Product>> GetAllAsync()
{
    var products = await _context.Products.ToListAsync(); // 1 запрос
    
    foreach (var product in products)
    {
        var category = await _context.Categories.FindAsync(product.CategoryId); // N запросов
        product.Category = category;
    }
    
    return products;
}

// ✅ Хорошо: 1 запрос
public async Task<List<Product>> GetAllAsync()
{
    return await _context.Products
        .Include(p => p.Category) // Eager loading
        .ToListAsync();
}
```

### ✅ DO: Используйте транзакции для multiple операций

```csharp
public async Task<Order> CreateOrderAsync(CreateOrderDto dto)
{
    using var transaction = await _context.Database.BeginTransactionAsync();
    
    try
    {
        // Создаём заказ
        var order = new Order { /* ... */ };
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        
        // Уменьшаем запасы
        foreach (var item in dto.Items)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            product.Stock -= item.Quantity;
        }
        await _context.SaveChangesAsync();
        
        await transaction.CommitAsync();
        return order;
    }
    catch
    {
        await transaction.RollbackAsync();
        throw;
    }
}
```

### ✅ DO: Добавляйте индексы для часто запрашиваемых полей

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Product>(entity =>
    {
        // Индекс для быстрого поиска по имени
        entity.HasIndex(e => e.Name);
        
        // Уникальный индекс
        entity.HasIndex(e => e.SKU).IsUnique();
        
        // Составной индекс
        entity.HasIndex(e => new { e.CategoryId, e.Price });
    });
}
```

---

## ✅ Валидация

### ✅ DO: Используйте FluentValidation

```bash
dotnet add package FluentValidation.AspNetCore
```

```csharp
// Validators/CreateProductDtoValidator.cs
public class CreateProductDtoValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .Length(2, 100).WithMessage("Name must be between 2 and 100 characters");
        
        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0")
            .LessThan(1000000).WithMessage("Price must be less than 1,000,000");
        
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("CategoryId is required");
    }
}

// Program.cs
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddFluentValidationAutoValidation();
```

### ✅ DO: Кастомные валидаторы

```csharp
public class CreateProductDtoValidator : AbstractValidator<CreateProductDto>
{
    private readonly IProductRepository _repository;
    
    public CreateProductDtoValidator(IProductRepository repository)
    {
        _repository = repository;
        
        // Проверка уникальности SKU
        RuleFor(x => x.SKU)
            .MustAsync(BeUniqueSKU)
            .WithMessage("SKU already exists");
    }
    
    private async Task<bool> BeUniqueSKU(string sku, CancellationToken token)
    {
        return !await _repository.ExistsBySKUAsync(sku);
    }
}
```

---

## 🚨 Обработка ошибок

### ✅ DO: Централизованная обработка через Middleware

```csharp
// Middleware/GlobalExceptionHandlingMiddleware.cs
public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger)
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

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        
        var response = exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
            ValidationException => (StatusCodes.Status400BadRequest, exception.Message),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            _ => (StatusCodes.Status500InternalServerError, "Internal server error")
        };
        
        context.Response.StatusCode = response.Item1;
        
        await context.Response.WriteAsJsonAsync(new
        {
            error = response.Item2,
            detail = exception.Message,
            traceId = context.TraceIdentifier
        });
    }
}
```

### ✅ DO: Кастомные исключения

```csharp
// Exceptions/NotFoundException.cs
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
    
    public NotFoundException(string name, object key)
        : base($"{name} with ID '{key}' was not found") { }
}

// Использование
public async Task<ProductDto> GetByIdAsync(int id)
{
    var product = await _repository.GetByIdAsync(id);
    
    if (product == null)
        throw new NotFoundException(nameof(Product), id);
    
    return _mapper.Map<ProductDto>(product);
}
```

### ✅ DO: Problem Details (RFC 7807)

```csharp
// Program.cs
builder.Services.AddProblemDetails();

// В контроллере
[HttpGet("{id}")]
public async Task<ActionResult<ProductDto>> GetById(int id)
{
    var product = await _service.GetByIdAsync(id);
    
    if (product == null)
    {
        return Problem(
            title: "Product not found",
            detail: $"Product with ID {id} does not exist",
            statusCode: StatusCodes.Status404NotFound
        );
    }
    
    return Ok(product);
}
```

---

## 🔒 Безопасность

### ✅ DO: Используйте HTTPS

```csharp
// Program.cs
if (!app.Environment.IsDevelopment())
{
    app.UseHsts(); // HTTP Strict Transport Security
}

app.UseHttpsRedirection();
```

### ✅ DO: Настройте CORS правильно

```csharp
// ❌ Плохо: разрешить всё (небезопасно)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// ✅ Хорошо: явно указываем разрешённые источники
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", builder =>
    {
        builder.WithOrigins("https://myapp.com", "https://www.myapp.com")
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials();
    });
});
```

### ✅ DO: Не храните секреты в коде

```csharp
// ❌ Плохо
var connectionString = "Server=myserver;Database=mydb;User=sa;Password=Pass123!";

// ✅ Хорошо: используйте appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// ✅ Ещё лучше: используйте User Secrets (для разработки)
// dotnet user-secrets init
// dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=..."

// ✅ В Production: используйте Azure Key Vault или переменные окружения
```

### ✅ DO: Валидируйте все входные данные

```csharp
// Никогда не доверяйте данным от пользователя
[HttpPost]
public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
{
    // [ApiController] автоматически валидирует ModelState
    // Но можно добавить дополнительную бизнес-валидацию
    
    if (dto.Price < 0)
        return BadRequest("Price cannot be negative");
    
    // ...
}
```

### ✅ DO: Используйте JWT для аутентификации

```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

// В контроллере
[Authorize]
[HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id) { }

[Authorize(Roles = "Admin")]
[HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id) { }
```

---

## ⚡ Производительность

### ✅ DO: Используйте пагинацию

```csharp
// DTOs/PagedResult.cs
public record PagedResult<T>(
    List<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages
);

// Repository
public async Task<PagedResult<Product>> GetPagedAsync(int page, int pageSize)
{
    var totalCount = await _context.Products.CountAsync();
    var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
    
    var items = await _context.Products
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();
    
    return new PagedResult<Product>(items, page, pageSize, totalCount, totalPages);
}

// Controller
[HttpGet]
public async Task<ActionResult<PagedResult<ProductDto>>> GetAll(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
{
    if (page < 1) page = 1;
    if (pageSize < 1 || pageSize > 100) pageSize = 10;
    
    var result = await _service.GetPagedAsync(page, pageSize);
    return Ok(result);
}
```

### ✅ DO: Используйте кэширование

```csharp
// Response caching
[ResponseCache(Duration = 60)] // 60 секунд
[HttpGet]
public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAllCategories()
{
    return Ok(await _service.GetAllCategoriesAsync());
}

// Memory cache
private readonly IMemoryCache _cache;

public async Task<ProductDto> GetByIdAsync(int id)
{
    var cacheKey = $"product_{id}";
    
    if (!_cache.TryGetValue(cacheKey, out ProductDto product))
    {
        product = await _repository.GetByIdAsync(id);
        
        if (product != null)
        {
            _cache.Set(cacheKey, product, TimeSpan.FromMinutes(5));
        }
    }
    
    return product;
}
```

### ✅ DO: Используйте Compression

```csharp
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<GzipCompressionProvider>();
    options.Providers.Add<BrotliCompressionProvider>();
});

app.UseResponseCompression();
```

---

## 🧪 Тестирование

### ✅ DO: Пишите unit тесты

```csharp
// Tests/Services/ProductServiceTests.cs
public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _repositoryMock = new Mock<IProductRepository>();
        _mapperMock = new Mock<IMapper>();
        _service = new ProductService(_repositoryMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductExists_ReturnsProduct()
    {
        // Arrange
        var product = new Product { Id = 1, Name = "Test" };
        var productDto = new ProductDto(1, "Test", 10.0m);
        
        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);
        
        _mapperMock
            .Setup(m => m.Map<ProductDto>(product))
            .Returns(productDto);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.Name.Should().Be("Test");
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductNotExists_ThrowsNotFoundException()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((Product)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetByIdAsync(999)
        );
    }
}
```

### ✅ DO: Пишите integration тесты

```csharp
public class ProductsControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProductsControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_ReturnsSuccessStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/api/products");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Create_WithValidData_ReturnsCreated()
    {
        // Arrange
        var product = new { Name = "Test", Price = 10.0 };
        var content = new StringContent(
            JsonSerializer.Serialize(product),
            Encoding.UTF8,
            "application/json"
        );

        // Act
        var response = await _client.PostAsync("/api/products", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}
```

---

## 📖 Документация

### ✅ DO: Используйте XML комментарии

```csharp
/// <summary>
/// Получить продукт по ID
/// </summary>
/// <param name="id">Уникальный идентификатор продукта</param>
/// <returns>Продукт с указанным ID</returns>
/// <response code="200">Продукт успешно найден</response>
/// <response code="404">Продукт с указанным ID не найден</response>
[HttpGet("{id}")]
[ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<ActionResult<ProductDto>> GetById(int id)
{
    // ...
}
```

### ✅ DO: Настройте Swagger правильно

```csharp
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Products API",
        Description = "API для управления продуктами",
        Contact = new OpenApiContact
        {
            Name = "Your Name",
            Email = "your.email@example.com"
        }
    });

    // XML комментарии
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);

    // JWT в Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
});
```

---

## 📝 Общие принципы

### SOLID принципы

1. **S - Single Responsibility**: Класс должен иметь одну причину для изменения
2. **O - Open/Closed**: Открыт для расширения, закрыт для модификации
3. **L - Liskov Substitution**: Подклассы должны заменять базовые классы
4. **I - Interface Segregation**: Много специфичных интерфейсов лучше одного общего
5. **D - Dependency Inversion**: Зависимости на абстракциях, не на конкретных классах

### DRY (Don't Repeat Yourself)

```csharp
// ❌ Плохо: дублирование кода
public async Task<Product> GetByIdAsync(int id)
{
    var product = await _context.Products.FindAsync(id);
    if (product == null)
        throw new NotFoundException($"Product with ID {id} not found");
    return product;
}

public async Task<Category> GetCategoryByIdAsync(int id)
{
    var category = await _context.Categories.FindAsync(id);
    if (category == null)
        throw new NotFoundException($"Category with ID {id} not found");
    return category;
}

// ✅ Хорошо: generic метод
public async Task<T> GetByIdOrThrowAsync<T>(int id) where T : class
{
    var entity = await _context.Set<T>().FindAsync(id);
    if (entity == null)
        throw new NotFoundException(typeof(T).Name, id);
    return entity;
}
```

---

## 🎯 Чек-лист перед деплоем

- [ ] Все тесты проходят
- [ ] Нет хардкод паролей и секретов
- [ ] HTTPS включен
- [ ] CORS настроен правильно
- [ ] Логирование работает
- [ ] Обработка ошибок настроена
- [ ] Swagger отключен в Production (или защищён)
- [ ] Connection strings в переменных окружения
- [ ] Валидация всех входных данных
- [ ] База данных с индексами
- [ ] Health checks настроены

---

**Помните: лучший код - это код, который легко читать, тестировать и поддерживать! 🚀**
