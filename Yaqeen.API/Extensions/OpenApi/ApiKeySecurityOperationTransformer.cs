using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Yaqeen.API.Extensions.OpenApi
{
    internal sealed class ApiKeySecurityOperationTransformer : IOpenApiOperationTransformer
    {
        public Task TransformAsync(
            OpenApiOperation operation,
            OpenApiOperationTransformerContext context,
            CancellationToken cancellationToken)
        {

            var isAnonymous = context.Description.ActionDescriptor.EndpointMetadata
                .OfType<Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute>()
                .Any();

            if (!isAnonymous)
            {
                operation.Security ??= [];
                operation.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("ApiKey", context.Document)] = []
                });
            }

            return Task.CompletedTask;
        }

    }
}
