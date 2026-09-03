using Motor.Inquiry.API.Middlewares.Logging;
using Serilog;
using Serilog.Events;

namespace Motor.Inquiry.API.Extensions.Infrastructure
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
            app.UseSerilogRequestLogging(option =>
            {
                option.GetLevel = (HttpContext, elapsed, ex) =>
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
            });

            return app;
        }
    }
}
