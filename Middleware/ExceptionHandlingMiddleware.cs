using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using task1.Models;

namespace task1.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                // Логируем и формируем единый ответ
                var requestId = context.Items["RequestId"]?.ToString() ?? string.Empty;
                _logger.LogError(ex, "[{RequestId}] Unhandled exception", requestId);

                var error = new ErrorResponse
                {
                    StatusCode = 400,
                    Message = ex.Message,
                    RequestId = requestId,
                    Timestamp = DateTime.UtcNow,
                    Details = ex.InnerException?.Message ?? ex.ToString()
                };

                context.Response.StatusCode = error.StatusCode;
                context.Response.ContentType = "application/json";

                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                var payload = JsonSerializer.Serialize(error, options);

                await context.Response.WriteAsync(payload);
            }
        }
    }
}