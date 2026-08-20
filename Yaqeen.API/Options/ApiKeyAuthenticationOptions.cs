using Microsoft.AspNetCore.Authentication;

namespace Yaqeen.API.Options
{
    public sealed class ApiKeyAuthenticationOptions : AuthenticationSchemeOptions
    {
        public const string DefaultScheme = "ApiKey";
        public const string HeaderName = "X-API-Key";
    }
}
