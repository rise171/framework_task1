using System.Diagnostics;
using System.Text;
using task1.Models;

namespace task1.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var requestId = Activity.Current?.Id ?? context.TraceIdentifier;
        context.Items["RequestId"] = requestId;

        // Логирование запроса
        _logger.LogInformation("Request {RequestId}: {Method} {Path} started",
            requestId, context.Request.Method, context.Request.Path);

        // Чтение тела запроса для логирования (только для небольших запросов)
        if (context.Request.ContentLength > 0 && context.Request.ContentLength < 32768)
        {
            context.Request.EnableBuffering();
            var body = await new StreamReader(context.Request.Body).ReadToEndAsync();
            context.Request.Body.Position = 0;
            _logger.LogDebug("Request {RequestId} body: {Body}", requestId, body);
        }

        // Перехват ответа для логирования
        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await _next(context);

            // Логирование ответа
            responseBody.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(responseBody).ReadToEndAsync();
            responseBody.Seek(0, SeekOrigin.Begin);

            _logger.LogInformation("Request {RequestId} completed with status {StatusCode}",
                requestId, context.Response.StatusCode);

            if (responseText.Length < 1000) // Логируем только небольшие ответы
            {
                _logger.LogDebug("Request {RequestId} response: {Response}", requestId, responseText);
            }

            await responseBody.CopyToAsync(originalBodyStream);
        }
        finally
        {
            context.Response.Body = originalBodyStream;
        }
    }
}