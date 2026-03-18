using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace task1.Middleware
{
    public class RequestTimingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestTimingMiddleware> _logger;

        public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            var sw = Stopwatch.StartNew();
            await _next(context);
            sw.Stop();

            var elapsed = sw.ElapsedMilliseconds;
            var requestId = context.Items["RequestId"]?.ToString() ?? string.Empty;

            // Добавим заголовок в ответ
            context.Response.Headers["X-Elapsed-Ms"] = elapsed.ToString();

            _logger.LogInformation("[{RequestId}] Execution time: {Elapsed} ms for {Method} {Path}",
                requestId, elapsed, context.Request.Method, context.Request.Path);
        }
    }
}