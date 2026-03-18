using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace task1.Middleware
{
    public class RequestIdMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestIdMiddleware> _logger;

        public RequestIdMiddleware(RequestDelegate next, ILogger<RequestIdMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            // Если клиент прислал request id — используем его, иначе создаём новый
            var requestId = context.Request.Headers.ContainsKey("X-Request-Id")
                ? context.Request.Headers["X-Request-Id"].ToString()
                : Guid.NewGuid().ToString();

            context.Items["RequestId"] = requestId;

            // Добавляем в ответ заголовок (полезно для клиентской трассировки)
            context.Response.OnStarting(() =>
            {
                if (!context.Response.Headers.ContainsKey("X-Request-Id"))
                    context.Response.Headers.Add("X-Request-Id", new[] { requestId });
                return Task.CompletedTask;
            });

            _logger.LogDebug("[{RequestId}] Assigned RequestId", requestId);
            await _next(context);
        }
    }
}