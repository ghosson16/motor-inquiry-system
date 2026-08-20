using System.Diagnostics;

namespace Motor.Inquiry.API.Middlewares.Logging
{
    public class HttpLoggingHandler(ILogger<HttpLoggingHandler> logger) : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Sending request to Yaqueen API: {Method} {Uri}", request.Method, request.RequestUri?.ToString());
            }

            var stopwatch = Stopwatch.StartNew();

            var response = await base.SendAsync(request, cancellationToken);

            stopwatch.Stop();


            var statusCode = (int)response.StatusCode;

            if (statusCode >= 200 && statusCode < 300 && logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Received response from Yaqueen API: {Method} {Uri} | Status: {StatusCode} | Duration {ElapsedMilliseconds}ms",
                 request.Method, request.RequestUri?.ToString(), statusCode, stopwatch.ElapsedMilliseconds);
            }
            else if (statusCode >= 400 && statusCode < 500)
            {
                logger.LogWarning("Received response from Yaqueen API: {Method} {Uri} | Status: {StatusCode} | Duration {ElapsedMilliseconds}ms",
                 request.Method, request.RequestUri?.ToString(), statusCode, stopwatch.ElapsedMilliseconds);
            }
            else
            {
                logger.LogError("Received response from Yaqueen API: {Method} {Uri} | Status: {StatusCode} | Duration {ElapsedMilliseconds}ms",
                 request.Method, request.RequestUri?.ToString(), statusCode, stopwatch.ElapsedMilliseconds);
            }

            return response;
        }
    }
}
