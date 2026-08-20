using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Yaqeen.Application.Common.Models;
using Yaqeen.Application.Resources;

namespace Yaqeen.API.Middlewares.ExceptionHandlers
{
    public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment hostEnvironment) : IExceptionHandler
    {
       
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {

                logger.LogError("Unhandler Server error occurred on path {path} :Message: {message}",
                    httpContext.Request.Path, exception.Message);

            var statusCode = StatusCodes.Status500InternalServerError;
            httpContext.Response.StatusCode = statusCode;

            var localizer = httpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResources>>();

            var response = ApiResponse<object>.FailureResponse(
                error: hostEnvironment.IsDevelopment() ? exception.Message : localizer["UnhandledServerError"].Value,
                message: localizer["InternalServerError"].Value);

            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);


            return true;
        }

    }
}
