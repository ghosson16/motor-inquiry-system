using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Localization;
using Motor.Inquiry.API.Options;
using Motor.Inquiry.Application.Common.Models;
using Motor.Inquiry.Application.Resources;

namespace Motor.Inquiry.API.Extensions
{
    public static class RateLimiterExtensions
    {
        public static IServiceCollection AddCustomRateLimiter(this IServiceCollection services, IConfiguration configuration) 
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.OnRejected = async (context, cancellationToken) =>
                {
                    var httpContext = context.HttpContext;
                    var localizer = httpContext.RequestServices.GetRequiredService< IStringLocalizer<SharedResources>>();
                    var logger = httpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("RateLimiting");

                    logger.LogWarning("Rate limit exceeded. Path: {Path}", httpContext.Request.Path);

                    var response = ApiResponse<object>.FailureResponse(
                        error: localizer["RateLimitExceeded"].Value,
                        message: localizer["TooManyRequests"].Value );

                    httpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;

                    await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);
                };

                var rateLimiterOptions = configuration.GetSection(CustomRateLimiterOptions.SectionName).Get<CustomRateLimiterOptions>()
                ?? new CustomRateLimiterOptions();

                options.AddTokenBucketLimiter("tokenPolicy", opt =>
                {
                    opt.TokenLimit = rateLimiterOptions.TokenLimit;
                    opt.TokensPerPeriod = rateLimiterOptions.TokensPerPeriod;
                    opt.ReplenishmentPeriod = TimeSpan.FromSeconds(rateLimiterOptions.ReplenishmentPeriodInSecond);
                    opt.AutoReplenishment = true;
                    opt.QueueLimit = rateLimiterOptions.QueueLimit;
                });
            });

            return services;
        }
    }
}
