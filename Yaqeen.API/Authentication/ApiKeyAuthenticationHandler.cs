using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Yaqeen.API.Options;
using Yaqeen.Application.Common.Models;
using Yaqeen.Application.Resources;

namespace Yaqeen.API.Authentication
{
    public sealed class ApiKeyAuthenticationHandler(
    IOptionsMonitor<ApiKeyAuthenticationOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IConfiguration configuration) : AuthenticationHandler<ApiKeyAuthenticationOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue(
                ApiKeyAuthenticationOptions.HeaderName, out var providedKey))
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            var expectedKey = configuration["ApiKey:Value"];
            if (string.IsNullOrEmpty(expectedKey))
            {
                return Task.FromResult(
                    AuthenticateResult.Fail("API key is not configured on the server."));
            }

            var providedBytes = Encoding.UTF8.GetBytes(providedKey.ToString());
            var expectedBytes = Encoding.UTF8.GetBytes(expectedKey);

            if (providedBytes.Length != expectedBytes.Length ||
                !CryptographicOperations.FixedTimeEquals(providedBytes, expectedBytes))
            {
                return Task.FromResult(AuthenticateResult.Fail("Invalid API key."));
            }

            var claims = new[]
            {
            new Claim(ClaimTypes.Name, "static-client"),
            new Claim("client_id", "static-client")
            };

            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return Task.FromResult(AuthenticateResult.Success(ticket));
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
