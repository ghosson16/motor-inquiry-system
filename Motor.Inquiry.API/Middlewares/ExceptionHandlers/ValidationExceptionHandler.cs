using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Motor.Inquiry.Application.Common.Models;
using Motor.Inquiry.Application.Resources;

namespace Motor.Inquiry.API.Middlewares.ExceptionHandlers
{
    public sealed class ValidationExceptionHandler(ILogger<ValidationExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not FluentValidation.ValidationException fluentEx)
            {
                return false;
            }

            var errorDetails = string.Join(" | ", fluentEx.Errors.Select(e => e.ErrorMessage));

            logger.LogWarning("Exception Type: {exceptionType} occurred on path {path}",
                exception.GetType().Name, httpContext.Request.Path);

            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

            var localizer = httpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResources>>();

            var errorMessages = fluentEx.Errors.Select(e => e.ErrorMessage).ToList();

            var response = ApiResponse<object>.FailureResponse(
                errors: errorMessages,
                message: localizer["ValidationError"].Value);

            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

            return true;

        }
    }
}
