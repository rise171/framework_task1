using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace task1.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            var requestId = context.Items["RequestId"]?.ToString() ?? string.Empty;
            _logger.LogInformation("[{RequestId}] --> {Method} {Path}", requestId, context.Request.Method, context.Request.Path);

            await _next(context);

            _logger.LogInformation("[{RequestId}] <-- {StatusCode} {Method} {Path}", requestId, context.Response.StatusCode, context.Request.Method, context.Request.Path);
        }
    }
}