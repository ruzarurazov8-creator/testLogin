# 📁 Примеры кода по модулям

Эта папка содержит практические примеры кода для каждого модуля учебного плана.

## Структура

```
examples/
├── Module1-FirstAPI/          # Модуль 1: Создание первого API
│   └── Program.cs
│
├── Module2-CRUD/              # Модуль 2: CRUD операции с хранением в памяти
│   ├── Models/
│   │   └── Product.cs
│   └── Controllers/
│       └── ProductsController.cs
│
├── Module3-Database/          # Модуль 3: Подключение Entity Framework Core
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Controllers/
│   │   └── ProductsController.cs
│   ├── Program.cs
│   └── appsettings.json
│
├── Module4-Architecture/      # Модуль 4: Repository Pattern + DI
│   ├── Repositories/
│   │   ├── IProductRepository.cs
│   │   └── ProductRepository.cs
│   ├── Controllers/
│   │   └── ProductsController.cs
│   └── Program.cs
│
├── Module5-Validation/        # Модуль 5: Валидация, обработка ошибок, документация
│   ├── Models/
│   │   └── Product.cs         # С атрибутами валидации
│   ├── Middleware/
│   │   └── ErrorHandlingMiddleware.cs
│   ├── Controllers/
│   │   └── ProductsController.cs  # С XML-документацией
│   └── Program.cs
│
├── QUICK-START.md             # Быстрый старт за 5 минут
└── README.md                  # Этот файл
```

## Как использовать примеры

### Вариант 1: Копировать код постепенно

1. Создайте новый проект:
   ```bash
   dotnet new webapi -n MyFirstApi
   cd MyFirstApi
   ```

2. Следуйте модулям по порядку, копируя соответствующие файлы.

### Вариант 2: Изучать код для понимания

- Откройте примеры в вашей IDE (VS Code, Visual Studio, Rider)
- Читайте комментарии в коде
- Сравнивайте разные модули, чтобы увидеть эволюцию архитектуры

## Ключевые концепции по модулям

### Модуль 1: Минимальный API
- ✅ `Program.cs` - точка входа
- ✅ Middleware pipeline
- ✅ Swagger UI

### Модуль 2: CRUD + REST
- ✅ Контроллеры и действия
- ✅ HTTP методы (GET, POST, PUT, DELETE)
- ✅ Маршрутизация
- ✅ Хранение в памяти

### Модуль 3: База данных
- ✅ Entity Framework Core
- ✅ DbContext
- ✅ Миграции
- ✅ Асинхронность (async/await)

### Модуль 4: Архитектура
- ✅ Repository Pattern
- ✅ Интерфейсы (абстракция)
- ✅ Dependency Injection
- ✅ Разделение ответственности

### Модуль 5: Production-ready
- ✅ Валидация данных (Data Annotations)
- ✅ Обработка ошибок (Middleware)
- ✅ Логирование (ILogger)
- ✅ Swagger документация (XML комментарии)

## Эволюция архитектуры

### Модуль 2 → Модуль 3
```
Контроллер → Память (List<Product>)
    ↓
Контроллер → Entity Framework Core → База данных
```

### Модуль 3 → Модуль 4
```
Контроллер → DbContext → База данных
    ↓
Контроллер → Repository → DbContext → База данных
```

**Зачем?**
- Слабое связывание (loose coupling)
- Тестируемость (можно создать FakeRepository)
- Изоляция бизнес-логики

### Модуль 4 → Модуль 5
```
Контроллер (без валидации) → Repository
    ↓
Контроллер (с валидацией, логированием, документацией) → Repository
+ Middleware для обработки ошибок
```

## Команды для работы с проектом

```bash
# Создание проекта
dotnet new webapi -n MyFirstApi

# Установка пакетов для БД
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet tool install --global dotnet-ef

# Миграции
dotnet ef migrations add InitialCreate
dotnet ef database update

# Запуск
dotnet run

# Сборка
dotnet build

# Тестирование
dotnet test
```

## Следующие шаги

После изучения всех модулей:

1. **Создайте свой проект** (например, Blog API, Todo API, E-commerce API)
2. **Добавьте аутентификацию** (JWT, Identity)
3. **Напишите тесты** (xUnit)
4. **Контейнеризируйте** (Docker)
5. **Разверните в облаке** (Azure, AWS)

## Полезные ссылки

- [Основное руководство](../ASP-NET-CORE-WEB-API-GUIDE.md)
- [Быстрый старт](./QUICK-START.md)
- [Официальная документация ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/)

---

**Удачи в изучении ASP.NET Core Web API! 🚀**
