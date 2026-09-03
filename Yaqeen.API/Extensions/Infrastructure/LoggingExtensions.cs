using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Events;
using Yaqeen.API.Middlewares.logging;

namespace Yaqeen.API.Extensions.Infrastructure
{
    public static class LoggingExtensions
    {
        public static WebApplicationBuilder AddCustomSerilog(this WebApplicationBuilder builder)
        {
            builder.Host.UseSerilog((context, services, loggerConfiguration) =>
            {
                loggerConfiguration
                .ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext()
                .Enrich.With<SensitiveDataMaskingEnricher>();
            });

            return builder;
        }

        public static IApplicationBuilder UseCustomSerilog(this IApplicationBuilder app)
        {
            app.UseSerilogRequestLogging(options =>
            {
                options.GetLevel = (HttpContext, elapsed, ex) =>
                {
                    var path = HttpContext.Request.Path.Value;
                    bool isStaticOrSwagger = path != null && (
                            path.StartsWith("/swagger") ||
                            path.EndsWith(".html") ||
                            path.EndsWith(".js") ||
                            path.EndsWith(".css") ||
                            path.EndsWith(".png") ||
                            path.EndsWith(".ico"));


                    if (isStaticOrSwagger)
                    {
                        return LogEventLevel.Verbose;
                    }

                    if (HttpContext.Response.StatusCode >= 400 && HttpContext.Response.StatusCode < 500)
                    {
                        return LogEventLevel.Warning;
                    }

                    if (ex != null | HttpContext.Response.StatusCode >= 500)
                    {
                        return LogEventLevel.Error;
                    }

                    return LogEventLevel.Information;
                };

                options.EnrichDiagnosticContext = (ctx, http) =>
                {
                    if (http.User.Identity?.IsAuthenticated == true)
                    {
                        ctx.Set("ApiKeyPrefix", http.User.FindFirst("api_key_prefix")?.Value);
                        ctx.Set("ClientId", http.User.FindFirst("client_id")?.Value);
                    }
                };
            });

            return app;
        }
    }

}
