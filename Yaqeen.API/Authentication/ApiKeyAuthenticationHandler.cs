using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Yaqeen.API.Options;
using Yaqeen.Application.Common.Models;
using Yaqeen.Application.Resources;
using Yaqeen.Application.ServiceContracts;

namespace Yaqeen.API.Authentication
{
    public sealed class ApiKeyAuthenticationHandler(
    IOptionsMonitor<ApiKeyAuthenticationOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IApiKeyService apiKeyService) : AuthenticationHandler<ApiKeyAuthenticationOptions>(options, logger, encoder)
    {
        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue(
                ApiKeyAuthenticationOptions.HeaderName, out var providedKey))
            {
                return await Task.FromResult(AuthenticateResult.NoResult());
            }

            var key = providedKey.ToString();
            var result = await apiKeyService.ValidateAsync(key);

            if (!result.IsValid)
            {
                Logger.LogWarning(
                 "API key authentication failed for prefix {Prefix}: {Reason}",
                 result.Prefix ?? "(none)", result.Reason);
                return AuthenticateResult.Fail(result.Reason ?? "Invalid API key.");
            }

            var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, result.KeyId!.Value.ToString()),
            new(ClaimTypes.Name, result.Name!),
            new("client_id", result.OwnerId!),
            new("api_key_prefix", result.Prefix!)
        };

            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return AuthenticateResult.Success(ticket);
        }


        protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
        {
            Response.StatusCode = StatusCodes.Status401Unauthorized;
            Response.ContentType = "application/problem+json";

            var localizer = Context.RequestServices.GetRequiredService<IStringLocalizer<SharedResources>>();

            var response = ApiResponse<object>.FailureResponse(
                error: localizer["UnauthorizedAccess"].Value,
                message: localizer["UnauthorizedException"].Value);

            await Response.WriteAsJsonAsync(response);
        }
    }

}
