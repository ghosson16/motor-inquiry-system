using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Motor.Inquiry.API.Options;

namespace Motor.Inquiry.API.Extensions.Infrastructure
{
    public static class HealthCheckExtensions
    {
        public static IServiceCollection AddCustomHealthChecks(this IServiceCollection services, IConfiguration configuration)
        {
            var yaqeenOptions = configuration.GetSection(YaqeenOptions.SectionName).Get<YaqeenOptions>()
                ?? new YaqeenOptions();

            services.AddHealthChecks()
                .AddUrlGroup(
                new Uri($"{yaqeenOptions.BaseUrl}/health"),
                name: "yaqeen-gateway")
                .AddProcessAllocatedMemoryHealthCheck(maximumMegabytesAllocated: 1000, name: "process-memory")
                .AddSqlServer(
                connectionString: configuration.GetConnectionString("DefaultConnection")!,
                name: "sql-database");

            return services;
        }

        public static IEndpointRouteBuilder UseCustomHealthChecks(this IEndpointRouteBuilder endpoint)
        {
            endpoint.MapHealthChecks("/health", new HealthCheckOptions
            {
                ResponseWriter = async (context, report) =>
                {
                    context.Response.ContentType = "application/json";

                    var response = new
                    {
                        status = report.Status.ToString(),
                        totalDurationMs = report.TotalDuration.TotalMilliseconds,
                        checks = report.Entries.Select(entry => new
                        {
                            name = entry.Key,
                            status = entry.Value.Status.ToString(),
                            description = entry.Value.Description,
                            durationMs = entry.Value.Duration.TotalMilliseconds,
                            error = entry.Value.Exception?.Message
                        })
                    };

                    var options = new System.Text.Json.JsonSerializerOptions
                    {
                        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                    };

                    await context.Response.WriteAsJsonAsync(response, options);
                }
            });

            return endpoint;
        }
    }
}
