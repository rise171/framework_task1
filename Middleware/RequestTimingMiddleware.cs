using System.Diagnostics;

namespace task1.Middleware;

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;

    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> _logger)
    {
        _next = next;
        this._logger = _logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = context.Items["RequestId"]?.ToString() ?? context.TraceIdentifier;

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            var elapsedMs = stopwatch.ElapsedMilliseconds;

            context.Items["RequestDuration"] = elapsedMs;

            _logger.LogInformation("Request {RequestId} took {ElapsedMs}ms",
                requestId, elapsedMs);

            // Добавляем заголовок с временем выполнения для отладки
            context.Response.Headers["X-Request-Duration-Ms"] = elapsedMs.ToString();
        }
    }
}