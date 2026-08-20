using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Yaqeen.Application.Common.Models;
using Yaqeen.Application.Exceptions;
using Yaqeen.Application.Resources;

namespace Yaqeen.API.Middlewares.ExceptionHandlers
{
    public sealed class AppExceptionHandler(ILogger<AppExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not AppException appException)
            {
                return false;
            }


            logger.LogWarning("Exception occurred on path {path}: {message}",
                    httpContext.Request.Path, exception.Message);
            var statusCode = (int)appException.StatusCode;
            httpContext.Response.StatusCode = statusCode;

            var localizer = httpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResources>>();
            var titleKey = appException.GetType().Name;

            var response = ApiResponse<object>.FailureResponse(
                error: appException.Message,
                message: localizer[titleKey].Value);

            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);


            return true;
        }
    }
}
