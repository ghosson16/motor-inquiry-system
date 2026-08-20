using Microsoft.Extensions.Localization;
using Motor.Inquiry.Application.Common.Models;
using Motor.Inquiry.Application.Exceptions;
using Motor.Inquiry.Application.Resources;
using System.Net;
using System.Net.Http.Json;

namespace Motor.Inquiry.Infrastructure.ExternalServices
{
    public static class HttpResponseExtensions
    {
        public static async Task<T> ReadOrThrowAsync<T>(
            this HttpResponseMessage response,
            IStringLocalizer<SharedResources> localizer,
            string? badRequestMessage = null,
            string? notFoundMessage = null,
            CancellationToken cancellationToken = default)
        {
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(cancellationToken);
                if (result != null && result.Data != null)
                {
                    return result.Data;
                }
            }

            throw response.StatusCode switch
            {
                HttpStatusCode.NotFound => new NotFoundException(notFoundMessage ?? localizer["ResourceNotFound"].Value),
                HttpStatusCode.BadRequest => new BadRequestException(badRequestMessage ?? localizer["InvalidRequest"].Value),
                HttpStatusCode.Unauthorized => new UnauthorizedException(localizer["UnauthorizedAccess"].Value),
                _ => new ExternalServiceException(localizer["ExternalServiceError"].Value),
            };
        }
    }
}
