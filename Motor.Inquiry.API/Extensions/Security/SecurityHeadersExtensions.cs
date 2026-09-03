namespace Motor.Inquiry.API.Extensions.Security
{
    public static class SecurityHeadersExtensions
    {
        public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
        {
            app.Use(async (context, next) =>
            {
                context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
                context.Response.Headers.Append("X-Frame-Options", "DENY");

                context.Response.Headers.Remove("x-powered-by");
                context.Response.Headers.Remove("x-aspnet-version");

                await next();
            });

            return app;
        }
    }
}
