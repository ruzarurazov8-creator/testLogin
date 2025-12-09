// Модуль 5: Настройка валидации, обработки ошибок и Swagger документации

using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using MyFirstApi.Data;
using MyFirstApi.Middleware;
using MyFirstApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

// DbContext и репозиторий
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// Контроллеры с настройками валидации
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Можно кастомизировать ответы валидации
        // options.InvalidModelStateResponseFactory = context => { ... };
    });

builder.Services.AddEndpointsApiExplorer();

// Настройка Swagger с документацией
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Products API",
        Version = "v1",
        Description = "API для управления продуктами - учебный проект",
        Contact = new OpenApiContact
        {
            Name = "Your Name",
            Email = "your.email@example.com",
            Url = new Uri("https://github.com/yourname")
        },
        License = new OpenApiLicense
        {
            Name = "MIT License",
            Url = new Uri("https://opensource.org/licenses/MIT")
        }
    });

    // Подключаем XML-комментарии (убедитесь, что в .csproj включен GenerateDocumentationFile)
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Middleware для обработки ошибок (должен быть первым!)
app.UseErrorHandling();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Products API V1");
        options.RoutePrefix = "swagger"; // URL: /swagger
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
