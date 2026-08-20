using Serilog.Context;

namespace Motor.Inquiry.API.Middlewares.Correlation
{
    public class CorrelationIdMiddleware(RequestDelegate next)
    {
        private const string CorrelationIdHeader = "X-Correlation-ID";

        public async Task InvokeAsync(HttpContext context)
        {
            var correlationId = GetOrCreateCorrelationId(context);

            context.Response.OnStarting(() =>
            {
                context.Response.Headers.TryAdd(CorrelationIdHeader, correlationId);
                return Task.CompletedTask;
            });

            using (LogContext.PushProperty("CorrelationId", correlationId))
            {
                await next(context);
            }
        }

        private static string GetOrCreateCorrelationId(HttpContext context)
        {
            if (context.Request.Headers.TryGetValue(CorrelationIdHeader, out var values))
            {
                var existing = values.ToString();
                if (!string.IsNullOrWhiteSpace(existing) && existing.Length <= 128)
                {
                    return existing;
                }
            }

            return Guid.NewGuid().ToString("D");
        }
    }

}
