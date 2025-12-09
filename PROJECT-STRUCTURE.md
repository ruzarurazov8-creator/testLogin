# 📁 Структура учебного проекта

Полное описание всех файлов и папок в этом учебном курсе по ASP.NET Core Web API.

---

## 🎯 Обзор

Этот репозиторий содержит **комплексный учебный курс** для изучения ASP.NET Core Web API от основ до продвинутого уровня.

**Целевая аудитория:** Разработчики, знакомые с основами C#, желающие освоить Web API.

**Общее время обучения:** 20-40 часов (зависит от темпа).

---

## 📂 Корневая директория

```
/workspace/
├── 📖 README.md                          # Главная страница (начните здесь!)
├── 📚 ASP-NET-CORE-WEB-API-GUIDE.md      # Полное руководство по модулям
├── ⚡ QUICK-START.md                     # Создайте API за 5 минут
├── 🔧 COMMANDS-CHEATSHEET.md             # Шпаргалка по командам
├── 📖 LEARNING-RESOURCES.md              # Книги, курсы, YouTube
├── 💪 EXERCISES.md                       # Практические упражнения
├── ✅ CHECKLIST.md                       # Чек-лист для самопроверки
├── 🌟 BEST-PRACTICES.md                  # Лучшие практики
├── ❓ FAQ.md                             # Часто задаваемые вопросы
├── 📁 PROJECT-STRUCTURE.md               # Этот файл
└── 📁 examples/                          # Примеры кода
```

---

## 📚 Основные документы

### 1. 📖 [README.md](./README.md)
**Назначение:** Главная точка входа в курс.

**Содержание:**
- Обзор всех материалов
- Быстрая навигация
- План обучения (минимальный/рекомендуемый/полный)
- Что вы изучите
- Технологический стек

**Когда читать:** Самое первое, что нужно открыть.

---

### 2. 📚 [ASP-NET-CORE-WEB-API-GUIDE.md](./ASP-NET-CORE-WEB-API-GUIDE.md)
**Назначение:** Основное подробное руководство.

**Содержание (8 разделов):**

#### 1. Введение и выбор технологии
- Что такое ASP.NET Core Web API
- Почему .NET 8 LTS
- Цикл поддержки версий

#### 2. Подготовка окружения
- Установка .NET SDK, IDE
- Проверка установки
- Установка инструментов

#### 3. Модуль 1: Первый API за 5 минут
- **Концепция:** MVC в API
- **Практика:** Создание проекта, запуск
- **Разбор:** Program.cs, контроллеры

#### 4. Модуль 2: CRUD операции
- **Концепция:** REST, HTTP методы
- **Практика:** ProductsController с CRUD
- **Разбор:** Маршрутизация

#### 5. Модуль 3: База данных
- **Концепция:** ORM, Entity Framework Core
- **Практика:** DbContext, миграции
- **Разбор:** Async/await

#### 6. Модуль 4: Архитектура
- **Концепция:** Repository Pattern, DI
- **Практика:** IProductRepository
- **Разбор:** Разделение слоёв

#### 7. Модуль 5: Production-ready
- **Концепция:** Валидация, обработка ошибок
- **Практика:** Data Annotations, Middleware
- **Разбор:** Swagger документация

#### 8. План развития
- Аутентификация (JWT)
- Тестирование (xUnit)
- Clean Architecture
- Docker, CI/CD

**Объём:** ~15000 слов, 200+ примеров кода.

**Время изучения:** 8-12 часов.

---

### 3. ⚡ [examples/QUICK-START.md](./examples/QUICK-START.md)
**Назначение:** Создать первый API за 5 минут.

**Содержание:**
- Команды для создания проекта
- Запуск и тестирование
- Структура проекта
- Полезные команды

**Когда использовать:** Если хотите быстро попробовать, не читая теорию.

**Время:** 5-10 минут.

---

### 4. 🔧 [COMMANDS-CHEATSHEET.md](./COMMANDS-CHEATSHEET.md)
**Назначение:** Справочник по всем полезным командам.

**Содержание:**
- Проект (создание, сборка, запуск)
- NuGet пакеты
- Entity Framework Core (миграции, БД)
- Тестирование
- Scaffolding
- Docker
- Переменные окружения

**Когда использовать:** Держите открытым во время разработки.

---

### 5. 📖 [LEARNING-RESOURCES.md](./LEARNING-RESOURCES.md)
**Назначение:** Дополнительные ресурсы для углубленного изучения.

**Содержание:**
- **Официальная документация:** Microsoft Learn, API docs
- **Книги:** Pro ASP.NET Core, Clean Architecture
- **YouTube каналы:** IAmTimCorey, Nick Chapsas, Milan Jovanović
- **Онлайн курсы:** Pluralsight, Udemy
- **Блоги:** Andrew Lock, Code Maze
- **Инструменты:** Postman, Azure Data Studio
- **Практика:** LeetCode, проектные идеи
- **Сообщества:** Stack Overflow, Reddit, Discord

**Объём:** 100+ ресурсов.

---

### 6. 💪 [EXERCISES.md](./EXERCISES.md)
**Назначение:** Практические упражнения для закрепления знаний.

**Содержание по модулям:**
- **Модуль 1:** Hello World API, Калькулятор API
- **Модуль 2:** Books API, Фильтрация и сортировка
- **Модуль 3:** Blog Posts API, Связи многие-ко-многим
- **Модуль 4:** Repository для Blog, Generic Repository
- **Модуль 5:** Валидация, Кастомные исключения
- **Финальный проект:** E-commerce API (полноценное приложение)

**Когда использовать:** После прохождения каждого модуля.

---

### 7. ✅ [CHECKLIST.md](./CHECKLIST.md)
**Назначение:** Чек-лист для самопроверки знаний.

**Содержание (5 уровней):**
- **Уровень 1:** Основы (C#, HTTP, контроллеры)
- **Уровень 2:** Работа с данными (EF Core, миграции)
- **Уровень 3:** Архитектура (DI, Repository)
- **Уровень 4:** Production-ready (валидация, ошибки, логирование)
- **Уровень 5:** Продвинутый (JWT, тесты, Clean Architecture)

**Дополнительно:**
- DevOps (Docker, CI/CD)
- Проектный опыт
- План развития

**Когда использовать:** Раз в 2-3 месяца для отслеживания прогресса.

---

### 8. 🌟 [BEST-PRACTICES.md](./BEST-PRACTICES.md)
**Назначение:** Лучшие практики разработки Web API.

**Содержание:**
- Структура проекта
- Контроллеры и маршрутизация (DO/DON'T)
- Модели данных (Entity vs DTO)
- Работа с базой данных (производительность)
- Валидация (FluentValidation)
- Обработка ошибок (Middleware)
- Безопасность (JWT, CORS, HTTPS)
- Производительность (пагинация, кэширование)
- Тестирование (Unit, Integration)
- Документация (Swagger)

**Объём:** 100+ примеров "правильно" vs "неправильно".

**Когда использовать:** При написании production кода.

---

### 9. ❓ [FAQ.md](./FAQ.md)
**Назначение:** Ответы на частые вопросы.

**Содержание:**
- Общие вопросы (.NET vs .NET Core, MVC vs API)
- Архитектура (Repository, Service, DTO)
- Entity Framework Core (миграции, N+1)
- Dependency Injection (Scoped/Transient/Singleton)
- API Design (HTTP методы, именование)
- Безопасность (JWT, секреты)
- Отладка и тестирование
- Deployment
- Производительность
- Обучение

**Когда использовать:** Если застряли с проблемой.

---

## 📁 Примеры кода (examples/)

### Структура

```
examples/
├── README.md                              # Обзор примеров
├── QUICK-START.md                         # Быстрый старт
│
├── Module1-FirstAPI/                      # Модуль 1
│   └── Program.cs
│
├── Module2-CRUD/                          # Модуль 2
│   ├── Models/
│   │   └── Product.cs
│   └── Controllers/
│       └── ProductsController.cs
│
├── Module3-Database/                      # Модуль 3
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Controllers/
│   │   └── ProductsController.cs
│   ├── Program.cs
│   └── appsettings.json
│
├── Module4-Architecture/                  # Модуль 4
│   ├── Repositories/
│   │   ├── IProductRepository.cs
│   │   └── ProductRepository.cs
│   ├── Controllers/
│   │   └── ProductsController.cs
│   └── Program.cs
│
└── Module5-Validation/                    # Модуль 5
    ├── Models/
    │   └── Product.cs                     # С валидацией
    ├── Middleware/
    │   └── ErrorHandlingMiddleware.cs
    ├── Controllers/
    │   └── ProductsController.cs          # С документацией
    └── Program.cs
```

### Описание модулей

#### Module1-FirstAPI
**Цель:** Минимальный рабочий API.

**Файлы:**
- `Program.cs` - конфигурация приложения

**Концепции:**
- Middleware pipeline
- Swagger UI
- Базовая структура

---

#### Module2-CRUD
**Цель:** CRUD операции с хранением в памяти.

**Файлы:**
- `Models/Product.cs` - модель данных
- `Controllers/ProductsController.cs` - CRUD эндпоинты

**Концепции:**
- REST API
- HTTP методы (GET, POST, PUT, DELETE)
- Маршрутизация
- ActionResult

---

#### Module3-Database
**Цель:** Подключение Entity Framework Core.

**Файлы:**
- `Data/AppDbContext.cs` - контекст БД
- `Controllers/ProductsController.cs` - работа с БД
- `Program.cs` - регистрация DbContext
- `appsettings.json` - connection string

**Концепции:**
- Entity Framework Core
- DbContext, DbSet
- Миграции
- Async/await
- Seed данные

---

#### Module4-Architecture
**Цель:** Применение Repository Pattern.

**Файлы:**
- `Repositories/IProductRepository.cs` - интерфейс
- `Repositories/ProductRepository.cs` - реализация
- `Controllers/ProductsController.cs` - использование репозитория
- `Program.cs` - регистрация в DI

**Концепции:**
- Repository Pattern
- Dependency Injection
- Интерфейсы
- Разделение ответственности
- Testability

---

#### Module5-Validation
**Цель:** Production-ready код.

**Файлы:**
- `Models/Product.cs` - с Data Annotations
- `Middleware/ErrorHandlingMiddleware.cs` - обработка ошибок
- `Controllers/ProductsController.cs` - с XML документацией
- `Program.cs` - полная настройка

**Концепции:**
- Валидация (Required, Range, StringLength)
- ModelState
- Централизованная обработка ошибок
- Логирование (ILogger)
- Swagger документация
- ProducesResponseType

---

## 📊 Карта обучения

### Новичок (0-1 месяц)
```
START
  ↓
📖 README.md (обзор)
  ↓
⚡ QUICK-START.md (5 мин)
  ↓
📚 GUIDE: Модули 1-2 (CRUD)
  ↓
💪 EXERCISES: Модуль 1-2
  ↓
📚 GUIDE: Модуль 3 (БД)
  ↓
💪 EXERCISES: Модуль 3
```

### Средний уровень (1-2 месяца)
```
📚 GUIDE: Модуль 4 (Архитектура)
  ↓
💪 EXERCISES: Модуль 4
  ↓
📚 GUIDE: Модуль 5 (Production)
  ↓
💪 EXERCISES: Модуль 5
  ↓
💪 EXERCISES: Финальный проект (E-commerce)
  ↓
🌟 BEST-PRACTICES (применить)
```

### Продвинутый (2-6 месяцев)
```
📚 GUIDE: Модуль 8 (План развития)
  ↓
📖 LEARNING-RESOURCES (книги, курсы)
  ↓
JWT Аутентификация
  ↓
Unit & Integration тесты
  ↓
Clean Architecture
  ↓
Docker, CI/CD
  ↓
✅ CHECKLIST (проверить знания)
```

---

## 🎯 Как использовать этот курс

### Сценарий 1: Полное обучение (с нуля)
1. Прочитайте [README.md](./README.md)
2. Следуйте [ASP-NET-CORE-WEB-API-GUIDE.md](./ASP-NET-CORE-WEB-API-GUIDE.md) по модулям
3. После каждого модуля делайте упражнения из [EXERCISES.md](./EXERCISES.md)
4. Держите [COMMANDS-CHEATSHEET.md](./COMMANDS-CHEATSHEET.md) под рукой
5. Применяйте [BEST-PRACTICES.md](./BEST-PRACTICES.md)
6. Проверяйте себя по [CHECKLIST.md](./CHECKLIST.md)

**Время:** 4-8 недель (20-40 часов).

### Сценарий 2: Быстрый старт
1. [QUICK-START.md](./examples/QUICK-START.md) - создайте API за 5 минут
2. Изучите примеры в `examples/Module2-CRUD`
3. Попробуйте создать свой API

**Время:** 2-3 часа.

### Сценарий 3: Справочник
- Застряли с проблемой → [FAQ.md](./FAQ.md)
- Забыли команду → [COMMANDS-CHEATSHEET.md](./COMMANDS-CHEATSHEET.md)
- Нужен пример кода → `examples/`
- Хотите улучшить код → [BEST-PRACTICES.md](./BEST-PRACTICES.md)

### Сценарий 4: Самооценка
1. Пройдите [CHECKLIST.md](./CHECKLIST.md)
2. Определите слабые места
3. Вернитесь к соответствующим модулям
4. Сделайте упражнения по этим темам

---

## 📈 Статистика курса

**Документация:**
- 10 markdown файлов
- ~50,000 слов
- 300+ примеров кода

**Примеры кода:**
- 5 модулей с практическими примерами
- 15+ файлов с кодом C#
- От простого к сложному

**Упражнения:**
- 10+ практических заданий
- 1 финальный проект (E-commerce API)

**Ресурсы:**
- 100+ внешних ссылок
- 10+ книг
- 10+ YouTube каналов
- 5+ онлайн курсов

---

## 🔄 Последовательность изучения файлов

### День 1-2: Знакомство
1. ✅ [README.md](./README.md) - обзор
2. ✅ [QUICK-START.md](./examples/QUICK-START.md) - быстрый старт

### Неделя 1: Основы
3. ✅ [GUIDE](./ASP-NET-CORE-WEB-API-GUIDE.md) - Модули 1-2
4. ✅ [examples/Module1-FirstAPI](./examples/Module1-FirstAPI/)
5. ✅ [examples/Module2-CRUD](./examples/Module2-CRUD/)
6. ✅ [EXERCISES](./EXERCISES.md) - Модули 1-2

### Неделя 2: База данных
7. ✅ [GUIDE](./ASP-NET-CORE-WEB-API-GUIDE.md) - Модуль 3
8. ✅ [examples/Module3-Database](./examples/Module3-Database/)
9. ✅ [EXERCISES](./EXERCISES.md) - Модуль 3

### Неделя 3: Архитектура
10. ✅ [GUIDE](./ASP-NET-CORE-WEB-API-GUIDE.md) - Модуль 4
11. ✅ [examples/Module4-Architecture](./examples/Module4-Architecture/)
12. ✅ [EXERCISES](./EXERCISES.md) - Модуль 4

### Неделя 4: Production-ready
13. ✅ [GUIDE](./ASP-NET-CORE-WEB-API-GUIDE.md) - Модуль 5
14. ✅ [examples/Module5-Validation](./examples/Module5-Validation/)
15. ✅ [BEST-PRACTICES](./BEST-PRACTICES.md)
16. ✅ [EXERCISES](./EXERCISES.md) - Модуль 5, финальный проект

### Неделя 5+: Углубление
17. ✅ [GUIDE](./ASP-NET-CORE-WEB-API-GUIDE.md) - Модуль 8 (план развития)
18. ✅ [LEARNING-RESOURCES](./LEARNING-RESOURCES.md)
19. ✅ [CHECKLIST](./CHECKLIST.md) - самопроверка

### Постоянно
- 🔧 [COMMANDS-CHEATSHEET](./COMMANDS-CHEATSHEET.md) - справочник
- ❓ [FAQ](./FAQ.md) - при проблемах

---

## 💡 Советы по навигации

### Хочу быстро начать
→ [QUICK-START.md](./examples/QUICK-START.md)

### Хочу полное обучение
→ [ASP-NET-CORE-WEB-API-GUIDE.md](./ASP-NET-CORE-WEB-API-GUIDE.md)

### Нужен пример кода
→ [examples/](./examples/)

### Застрял с проблемой
→ [FAQ.md](./FAQ.md)

### Забыл команду
→ [COMMANDS-CHEATSHEET.md](./COMMANDS-CHEATSHEET.md)

### Хочу практиковаться
→ [EXERCISES.md](./EXERCISES.md)

### Проверить знания
→ [CHECKLIST.md](./CHECKLIST.md)

### Улучшить код
→ [BEST-PRACTICES.md](./BEST-PRACTICES.md)

### Узнать больше
→ [LEARNING-RESOURCES.md](./LEARNING-RESOURCES.md)

---

## 🎓 Заключение

Этот курс спроектирован как **полное руководство** для изучения ASP.NET Core Web API.

**Ключевые преимущества:**
✅ Структурированный подход (от основ к продвинутым темам)  
✅ Теория + практика (концепции + код)  
✅ Множество примеров (15+ файлов с кодом)  
✅ Упражнения для закрепления  
✅ Справочные материалы (команды, FAQ)  
✅ Ресурсы для углубленного изучения  

**Следуйте этой структуре, и через 1-2 месяца вы сможете создавать профессиональные Web API! 🚀**

---

## 🔗 Быстрые ссылки

| Файл | Назначение | Время |
|------|-----------|--------|
| [README.md](./README.md) | Главная страница | 5 мин |
| [ASP-NET-CORE-WEB-API-GUIDE.md](./ASP-NET-CORE-WEB-API-GUIDE.md) | Основное руководство | 8-12 часов |
| [QUICK-START.md](./examples/QUICK-START.md) | Быстрый старт | 5 мин |
| [COMMANDS-CHEATSHEET.md](./COMMANDS-CHEATSHEET.md) | Шпаргалка команд | Справочно |
| [LEARNING-RESOURCES.md](./LEARNING-RESOURCES.md) | Ресурсы | Постоянно |
| [EXERCISES.md](./EXERCISES.md) | Упражнения | 10-20 часов |
| [CHECKLIST.md](./CHECKLIST.md) | Самопроверка | 30 мин |
| [BEST-PRACTICES.md](./BEST-PRACTICES.md) | Лучшие практики | Справочно |
| [FAQ.md](./FAQ.md) | Вопросы-ответы | По мере надобности |

---

**Удачи в изучении! 🎉**
