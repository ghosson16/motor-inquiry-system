using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Motor.Inquiry.Application.Common.Models;
using Motor.Inquiry.Application.Exceptions;
using Motor.Inquiry.Application.Resources;

namespace Motor.Inquiry.API.Middlewares.ExceptionHandlers
{
    public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment hostEnvironment) : IExceptionHandler
    {

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {

            logger.LogError("Unhandled Server error occurred on path {path} :Message: {message}",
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
