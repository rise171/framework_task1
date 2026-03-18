using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using task1.Middleware;
using task1.Services;

var builder = WebApplication.CreateBuilder(args);

// Регистрация репозитория
builder.Services.AddSingleton<IItemRepository, InMemoryItemRepository>();

// Регистрация контроллеров
builder.Services.AddControllers();

// Регистрация логирования (по умолчанию уже есть)
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

// Подключаем middleware
app.UseMiddleware<RequestIdMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Маршруты для контроллеров
app.MapControllers();

// Запуск приложения
app.Run();