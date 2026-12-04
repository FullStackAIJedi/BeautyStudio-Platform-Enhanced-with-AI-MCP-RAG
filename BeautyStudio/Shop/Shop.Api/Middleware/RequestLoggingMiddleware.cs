namespace Shop.Api.Middleware
{
    using System.Diagnostics;
    using System.Security.Claims;

    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;

    using Serilog.Context;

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
            // Вземаме Request ID и User ID
            var requestId = context.TraceIdentifier;
            var userId = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Anonymous";

            // Добавяме контекст към всички логове в тази заявка
            using (LogContext.PushProperty("RequestId", requestId))
            using (LogContext.PushProperty("UserId", userId))
            {
                var stopwatch = Stopwatch.StartNew();

                _logger.LogInformation("Handling {Method} {Path}", context.Request.Method, context.Request.Path);

                try
                {
                    await _next(context);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unhandled exception during {Method} {Path}", context.Request.Method, context.Request.Path);
                    throw;
                }
                finally
                {
                    stopwatch.Stop();
                    _logger.LogInformation("Finished {Method} {Path} with {StatusCode} in {Elapsed} ms",
                        context.Request.Method, context.Request.Path, context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
                }
            }
        }
    }
}
