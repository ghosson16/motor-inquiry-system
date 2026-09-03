using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Yaqeen.API.Options;

namespace Yaqeen.API.Extensions.OpenApi
{
    internal sealed class ApiKeySecurityDocumentTransformer : IOpenApiDocumentTransformer
    {
        public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
        {
            var schemes = new Dictionary<string, IOpenApiSecurityScheme>
            {
                ["ApiKey"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.ApiKey,
                    Name = ApiKeyAuthenticationOptions.HeaderName,
                    In = ParameterLocation.Header,
                    Description = "API key sent in the X-API-Key header."
                }
            };

            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes = schemes;

            return Task.CompletedTask;
        }
    }
}
