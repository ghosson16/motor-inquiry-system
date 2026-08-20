using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Motor.Inquiry.API.Options
{
    public class ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider) : IConfigureOptions<SwaggerGenOptions>
    {
        private readonly IApiVersionDescriptionProvider _provider = provider;

        public void Configure(SwaggerGenOptions options)
        {
            foreach (var description in _provider.ApiVersionDescriptions)
            {
                options.SwaggerDoc(description.GroupName, CreateInfoForApiVersion(description));
            }

            var xmlFiles = Directory.GetFiles(AppContext.BaseDirectory, "*.xml");
            foreach(var xmlFile in xmlFiles)
            {
                options.IncludeXmlComments(xmlFile, true);
            }
        }
        private static OpenApiInfo CreateInfoForApiVersion(ApiVersionDescription description)
        {
            var info = new OpenApiInfo
            {
                Title = $"Motor Inquiry API {description.ApiVersion}",
                Version = description.ApiVersion.ToString()
            };
            return info;
        }
    }
}
