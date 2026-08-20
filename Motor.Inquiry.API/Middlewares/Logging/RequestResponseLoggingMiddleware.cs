namespace Motor.Inquiry.API.Middlewares.Logging
{
    public class RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
    {

        public async Task InvokeAsync(HttpContext context)
        {


            var path = context.Request.Path.Value;

            bool isStaticOrSwagger = path != null && (
                path.StartsWith("/swagger") ||
                path.EndsWith(".html") ||
                path.EndsWith(".js") ||
                path.EndsWith(".css") ||
                path.EndsWith(".png") ||
                path.EndsWith(".ico"));


            if (!isStaticOrSwagger)
            {
                if (logger.IsEnabled(LogLevel.Information))
                {
                    logger.LogInformation("Incoming request: {Method} {Path}",
                        context.Request.Method,
                        context.Request.Path
                        );
                }
            }

            await next(context);

        }
    }
}
