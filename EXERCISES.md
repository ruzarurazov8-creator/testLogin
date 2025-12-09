# 💪 Практические упражнения

Эти упражнения помогут закрепить знания, полученные из учебного руководства. Каждое упражнение соответствует определённому модулю.

---

## 📝 Как использовать эти упражнения

1. **Сначала пройдите соответствующий модуль** в основном руководстве
2. **Попробуйте решить без подглядывания** в примеры
3. **Если застряли** - посмотрите подсказку
4. **Проверьте решение** в папке `examples/`
5. **Экспериментируйте** - добавьте свои фичи

---

## 🎯 Модуль 1: Первый API

### Упражнение 1.1: Hello World API
**Задача:** Создайте простой API с одним эндпоинтом, который возвращает приветствие.

**Требования:**
- Создайте контроллер `GreetingController`
- Добавьте метод `GET /api/greeting` который возвращает `"Hello, World!"`
- Добавьте метод `GET /api/greeting/{name}` который возвращает `"Hello, {name}!"`

<details>
<summary>💡 Подсказка</summary>

```csharp
[ApiController]
[Route("api/[controller]")]
public class GreetingController : ControllerBase
{
    [HttpGet]
    public ActionResult<string> Get()
    {
        return Ok("Hello, World!");
    }

    [HttpGet("{name}")]
    public ActionResult<string> GetByName(string name)
    {
        return Ok($"Hello, {name}!");
    }
}
```
</details>

### Упражнение 1.2: Калькулятор API
**Задача:** Создайте API-калькулятор с базовыми операциями.

**Требования:**
- `GET /api/calculator/add?a=5&b=3` → `8`
- `GET /api/calculator/subtract?a=10&b=4` → `6`
- `GET /api/calculator/multiply?a=6&b=7` → `42`
- `GET /api/calculator/divide?a=20&b=5` → `4`

<details>
<summary>💡 Подсказка</summary>

Используйте параметры запроса `[FromQuery]`:

```csharp
[HttpGet("add")]
public ActionResult<double> Add([FromQuery] double a, [FromQuery] double b)
{
    return Ok(a + b);
}
```
</details>

---

## 🧱 Модуль 2: CRUD операции

### Упражнение 2.1: Books API
**Задача:** Создайте API для управления книгами (в памяти).

**Модель:**
```csharp
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }
    public string ISBN { get; set; }
}
```

**Требования:**
- `GET /api/books` - получить все книги
- `GET /api/books/{id}` - получить книгу по ID
- `POST /api/books` - создать новую книгу
- `PUT /api/books/{id}` - обновить книгу
- `DELETE /api/books/{id}` - удалить книгу
- Используйте `List<Book>` для хранения

**Тестовые данные:**
```csharp
private static List<Book> _books = new List<Book>
{
    new Book { Id = 1, Title = "Clean Code", Author = "Robert Martin", Year = 2008, ISBN = "978-0132350884" },
    new Book { Id = 2, Title = "C# in Depth", Author = "Jon Skeet", Year = 2019, ISBN = "978-1617294532" }
};
```

### Упражнение 2.2: Фильтрация и сортировка
**Задача:** Добавьте к Books API возможность фильтрации и сортировки.

**Требования:**
- `GET /api/books?author=Martin` - фильтр по автору
- `GET /api/books?year=2008` - фильтр по году
- `GET /api/books?sortBy=title` - сортировка по названию
- `GET /api/books?sortBy=year&order=desc` - сортировка по году (по убыванию)

<details>
<summary>💡 Подсказка</summary>

```csharp
[HttpGet]
public ActionResult<IEnumerable<Book>> GetAll(
    [FromQuery] string? author = null,
    [FromQuery] int? year = null,
    [FromQuery] string? sortBy = null,
    [FromQuery] string? order = "asc")
{
    var books = _books.AsQueryable();

    if (!string.IsNullOrEmpty(author))
        books = books.Where(b => b.Author.Contains(author, StringComparison.OrdinalIgnoreCase));

    if (year.HasValue)
        books = books.Where(b => b.Year == year.Value);

    // Сортировка
    if (!string.IsNullOrEmpty(sortBy))
    {
        books = sortBy.ToLower() switch
        {
            "title" => order == "desc" ? books.OrderByDescending(b => b.Title) : books.OrderBy(b => b.Title),
            "year" => order == "desc" ? books.OrderByDescending(b => b.Year) : books.OrderBy(b => b.Year),
            _ => books
        };
    }

    return Ok(books.ToList());
}
```
</details>

---

## 💾 Модуль 3: База данных

### Упражнение 3.1: Blog Posts API
**Задача:** Создайте API для блога с постами и категориями.

**Модели:**
```csharp
public class Post
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime PublishedDate { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; }
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Post> Posts { get; set; } = new List<Post>();
}
```

**Требования:**
1. Создайте `BlogDbContext` с двумя `DbSet` (Posts, Categories)
2. Добавьте seed данных (3 категории, 5 постов)
3. Создайте миграцию и примените её
4. Создайте контроллеры для Posts и Categories
5. В `GET /api/posts` включите связанную категорию (`.Include()`)

<details>
<summary>💡 Подсказка для DbContext</summary>

```csharp
public class BlogDbContext : DbContext
{
    public BlogDbContext(DbContextOptions<BlogDbContext> options) : base(options) { }

    public DbSet<Post> Posts { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Technology" },
            new Category { Id = 2, Name = "Travel" },
            new Category { Id = 3, Name = "Food" }
        );

        // Seed Posts
        modelBuilder.Entity<Post>().HasData(
            new Post { Id = 1, Title = ".NET 8 is here!", Content = "...", PublishedDate = DateTime.Now, CategoryId = 1 }
        );
    }
}
```
</details>

### Упражнение 3.2: Связи многие-ко-многим
**Задача:** Добавьте теги (Tags) к постам (связь многие-ко-многим).

**Модель:**
```csharp
public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Post> Posts { get; set; } = new List<Post>();
}

// Обновите Post
public class Post
{
    // ... существующие свойства
    public List<Tag> Tags { get; set; } = new List<Tag>();
}
```

**Требования:**
- Настройте связь многие-ко-многим в `OnModelCreating`
- Создайте миграцию
- В `GET /api/posts/{id}` возвращайте пост с категорией и тегами

---

## 🏗️ Модуль 4: Архитектура

### Упражнение 4.1: Repository для Blog
**Задача:** Примените Repository Pattern к Blog API из упражнения 3.1.

**Требования:**
1. Создайте интерфейсы:
   - `IPostRepository`
   - `ICategoryRepository`
2. Создайте реализации:
   - `PostRepository`
   - `CategoryRepository`
3. Зарегистрируйте в DI
4. Обновите контроллеры для использования репозиториев

<details>
<summary>💡 Подсказка для IPostRepository</summary>

```csharp
public interface IPostRepository
{
    Task<IEnumerable<Post>> GetAllAsync();
    Task<Post?> GetByIdAsync(int id);
    Task<IEnumerable<Post>> GetByCategoryAsync(int categoryId);
    Task<Post> CreateAsync(Post post);
    Task<bool> UpdateAsync(Post post);
    Task<bool> DeleteAsync(int id);
}
```
</details>

### Упражнение 4.2: Generic Repository
**Задача:** Создайте универсальный (generic) репозиторий.

**Требования:**
```csharp
public interface IRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<T> CreateAsync(T entity);
    Task<bool> UpdateAsync(T entity);
    Task<bool> DeleteAsync(int id);
}

public class Repository<T> : IRepository<T> where T : class
{
    private readonly DbContext _context;
    private readonly DbSet<T> _dbSet;

    public Repository(DbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    // Реализуйте методы...
}
```

---

## ✅ Модуль 5: Валидация и обработка ошибок

### Упражнение 5.1: Валидация для Blog
**Задача:** Добавьте валидацию к моделям Blog API.

**Требования для Post:**
- Title: обязательно, 5-200 символов
- Content: обязательно, минимум 50 символов
- PublishedDate: не может быть в будущем
- CategoryId: должна существовать категория

**Требования для Category:**
- Name: обязательно, 3-50 символов, уникально

<details>
<summary>💡 Подсказка с FluentValidation</summary>

```bash
dotnet add package FluentValidation.AspNetCore
```

```csharp
public class PostValidator : AbstractValidator<Post>
{
    public PostValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .Length(5, 200);

        RuleFor(x => x.Content)
            .NotEmpty()
            .MinimumLength(50);

        RuleFor(x => x.PublishedDate)
            .LessThanOrEqualTo(DateTime.Now)
            .WithMessage("Published date cannot be in the future");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0);
    }
}
```
</details>

### Упражнение 5.2: Кастомные исключения
**Задача:** Создайте кастомные исключения и обработчик.

**Требования:**
1. Создайте исключения:
   - `NotFoundException` - для 404
   - `ValidationException` - для ошибок валидации
   - `ConflictException` - для 409 (дубликаты)

2. Создайте Middleware для обработки:
   ```csharp
   public class ExceptionHandlingMiddleware
   {
       // Обрабатывайте разные типы исключений
       // NotFoundException -> 404
       // ValidationException -> 400
       // ConflictException -> 409
       // Остальное -> 500
   }
   ```

3. Используйте в контроллере:
   ```csharp
   [HttpGet("{id}")]
   public async Task<ActionResult<Post>> GetById(int id)
   {
       var post = await _repository.GetByIdAsync(id);
       if (post == null)
           throw new NotFoundException($"Post with ID {id} not found");
       
       return Ok(post);
   }
   ```

---

## 🚀 Финальный проект

### Задача: E-commerce API
**Описание:** Создайте полноценный API для интернет-магазина.

**Сущности:**
- **Product** (продукт)
  - Id, Name, Description, Price, Stock, CategoryId
- **Category** (категория)
  - Id, Name
- **Customer** (покупатель)
  - Id, FirstName, LastName, Email
- **Order** (заказ)
  - Id, CustomerId, OrderDate, TotalAmount, Status
- **OrderItem** (позиция заказа)
  - Id, OrderId, ProductId, Quantity, UnitPrice

**Требования:**

1. **Архитектура:**
   - Repository Pattern для всех сущностей
   - Dependency Injection
   - Разделение на слои (Controllers, Repositories, Models)

2. **Функциональность:**
   - CRUD для Products, Categories, Customers
   - Создание заказа (с позициями)
   - Получение заказов покупателя
   - Обновление статуса заказа
   - Расчёт общей суммы заказа

3. **Валидация:**
   - Email в правильном формате
   - Price и Stock не могут быть отрицательными
   - Quantity в заказе должен быть > 0
   - Проверка наличия товара на складе

4. **Обработка ошибок:**
   - Централизованный Middleware
   - Кастомные исключения
   - Логирование

5. **Документация:**
   - Swagger с XML комментариями
   - Описания всех эндпоинтов

6. **Дополнительно (бонус):**
   - Pagination для списков
   - Фильтрация продуктов по цене
   - Поиск по имени продукта
   - Статистика (топ продуктов, общая выручка)

**Эндпоинты:**
```
Products:
  GET    /api/products
  GET    /api/products/{id}
  POST   /api/products
  PUT    /api/products/{id}
  DELETE /api/products/{id}
  GET    /api/products/search?q=laptop

Categories:
  GET    /api/categories
  GET    /api/categories/{id}
  POST   /api/categories
  PUT    /api/categories/{id}
  DELETE /api/categories/{id}
  GET    /api/categories/{id}/products

Customers:
  GET    /api/customers
  GET    /api/customers/{id}
  POST   /api/customers
  PUT    /api/customers/{id}
  DELETE /api/customers/{id}

Orders:
  GET    /api/orders
  GET    /api/orders/{id}
  POST   /api/orders
  GET    /api/customers/{id}/orders
  PATCH  /api/orders/{id}/status
```

<details>
<summary>💡 Пример модели Order</summary>

```csharp
public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();
}

public enum OrderStatus
{
    Pending,
    Processing,
    Shipped,
    Delivered,
    Cancelled
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```
</details>

---

## 🎓 Критерии оценки финального проекта

Проверьте себя:

### ✅ Основы (обязательно)
- [ ] Все CRUD операции работают
- [ ] Используется Entity Framework Core
- [ ] Есть миграции
- [ ] Swagger документация доступна
- [ ] API возвращает правильные HTTP коды

### ✅ Архитектура (обязательно)
- [ ] Применён Repository Pattern
- [ ] Dependency Injection настроен правильно
- [ ] Контроллеры не содержат бизнес-логику

### ✅ Качество кода (обязательно)
- [ ] Валидация данных
- [ ] Обработка ошибок
- [ ] Async/await используется везде
- [ ] Код читаем и структурирован

### ⭐ Бонусные фичи (опционально)
- [ ] FluentValidation вместо Data Annotations
- [ ] AutoMapper для DTO
- [ ] Pagination
- [ ] Фильтрация и сортировка
- [ ] Логирование (Serilog)
- [ ] Unit тесты (xUnit)
- [ ] Docker контейнер
- [ ] CI/CD pipeline

---

## 🎯 Следующие шаги

После завершения упражнений:

1. **Покажите код другим** - получите фидбек
2. **Разместите на GitHub** - в портфолио
3. **Добавьте JWT аутентификацию**
4. **Напишите тесты**
5. **Деплой в облако** (Azure, AWS, Heroku)
6. **Изучите Clean Architecture**

---

## 💬 Обратная связь

Если у вас возникли вопросы по упражнениям:
- Stack Overflow: [asp.net-core](https://stackoverflow.com/questions/tagged/asp.net-core)
- Reddit: [r/dotnet](https://www.reddit.com/r/dotnet/)
- Discord: [C# Community](https://discord.gg/csharp)

---

**Удачи с упражнениями! Практика - ключ к мастерству. 🚀**
