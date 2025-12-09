// Модуль 5: Централизованная обработка ошибок через Middleware

using System.Net;
using System.Text.Json;

namespace MyFirstApi.Middleware
{
    /// <summary>
    /// Middleware для глобальной обработки исключений
    /// Перехватывает все необработанные ошибки и возвращает единообразный JSON-ответ
    /// </summary>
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
                // Передаём запрос дальше по pipeline
                await _next(context);
            }
            catch (Exception ex)
            {
                // Логируем ошибку
                _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
                
                // Обрабатываем ошибку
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
                    // В Production не показывайте детали ошибок!
                    detail = exception.Message,
                    // Можно добавить trace ID для отслеживания
                    traceId = context.TraceIdentifier
                }
            };

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            return context.Response.WriteAsync(
                JsonSerializer.Serialize(response, jsonOptions)
            );
        }
    }

    /// <summary>
    /// Extension method для удобной регистрации middleware
    /// </summary>
    public static class ErrorHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ErrorHandlingMiddleware>();
        }
    }
}
