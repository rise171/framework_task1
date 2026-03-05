using task1.Middleware;
using task1.Services;
var builder = WebApplication.CreateBuilder(args);

// Добавление сервисов
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen(); // ← Закомментируйте эту строку

// Регистрация репозитория как singleton для хранения в памяти
builder.Services.AddSingleton<ItemRepository, InMemoryItemRepository>();

// Настройка логирования
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();          // ← Закомментируйте
//     app.UseSwaggerUI();        // ← Закомментируйте
// }

// 1. Сначала логирование
app.UseMiddleware<RequestLoggingMiddleware>();

// 2. Затем измерение времени
app.UseMiddleware<RequestTimingMiddleware>();

// 3. Обработка исключений
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();