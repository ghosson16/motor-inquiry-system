using Asp.Versioning;
using Asp.Versioning.ApiExplorer;

namespace Yaqeen.API.Extensions.OpenApi
{
    public static class ApiVersioningExtensions
    {
        public static IServiceCollection AddCustomApiVersioning(this IServiceCollection services)
        {
            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
            })
                .AddApiExplorer(options =>
                {
                    options.GroupNameFormat = "'v'VVV";
                    options.SubstituteApiVersionInUrl = true;
                });

            services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer<ApiKeySecurityDocumentTransformer>();
                options.AddOperationTransformer<ApiKeySecurityOperationTransformer>();
            });

            return services;
        }

        public static WebApplication UseCustomApiVersioning(this WebApplication app)
        {
            app.MapOpenApi();
            app.UseSwaggerUI(options =>
            {
                var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
                foreach (var description in provider.ApiVersionDescriptions)
                {
                    options.SwaggerEndpoint($"/openapi/{description.GroupName}.json", description.GroupName.ToUpperInvariant());
                }

                options.RoutePrefix = string.Empty;
            });

            return app;
        }
    }
}
