// Модуль 1: Первый API за 5 минут
// Минималистичный подход .NET 8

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
