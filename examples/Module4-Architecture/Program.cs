// Модуль 4: Регистрация репозитория в DI-контейнере

using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;
using MyFirstApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Регистрируем DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Регистрируем репозиторий в DI-контейнере
// AddScoped - создаётся один раз на HTTP-запрос (подходит для репозиториев)
builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
