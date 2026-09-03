using Motor.Inquiry.API.Middlewares.Logging;
using Motor.Inquiry.API.Options;
using Motor.Inquiry.Application.ServiceContracts;
using Motor.Inquiry.Infrastructure.ExternalServices;
using Polly;
using Polly.Contrib.WaitAndRetry;
using Polly.Extensions.Http;
using Polly.Retry;

namespace Motor.Inquiry.API.Extensions.Infrastructure
{
    public static class HttpClientExtensions
    {
        public static IServiceCollection AddYaqeenHttpClient(this IServiceCollection services, IConfiguration configuration)
        {
            var yaqeenOptions = configuration.GetSection(YaqeenOptions.SectionName).Get<YaqeenOptions>()
                ?? new YaqeenOptions();

            services.AddHttpClient<IYaqeenGateway, YaqeenGateway>(httpClient =>
            {
                if (string.IsNullOrEmpty(yaqeenOptions.BaseUrl))
                {
                    throw new InvalidOperationException("External Service Url is missing in configuration.");
                }
                var url =
                httpClient.BaseAddress = new Uri(yaqeenOptions.BaseUrl);
                httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
                httpClient.DefaultRequestHeaders.Add("X-API-Key", yaqeenOptions.ApiKey);
            })
                .AddHttpMessageHandler<HttpLoggingHandler>()
                .AddPolicyHandler(GetRetryPolicy(yaqeenOptions));
            return services;
        }

        private static AsyncRetryPolicy<HttpResponseMessage> GetRetryPolicy(YaqeenOptions yaqeenOptions)
        {
            var delay = Backoff.DecorrelatedJitterBackoffV2(
                medianFirstRetryDelay: TimeSpan.FromSeconds(yaqeenOptions.MedianFirstRetryDelayInSeconds),
                retryCount: yaqeenOptions.RetryCount);

            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                .WaitAndRetryAsync(
                sleepDurations: delay,
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    Console.WriteLine($"[Polly Retry] Attempt {retryCount} failed. Waiting {timespan.TotalSeconds:F2}s before retrying.");
                }
                );
        }
    }
}
