using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yaqeen.Application.DTOs.ApiKey;
using Yaqeen.Application.ServiceContracts;

namespace Yaqeen.API.Controllers
{
    public class ApiKeyController(IApiKeyService apiKeyService) : BaseController
    {
        /// <summary>
        /// Generates a new API key for the specified client.
        /// 
        /// </summary>
        /// <param name="apiKeyRequest"></param> The request should include the client name, client ID, and an optional expiration period in days.
        /// <param name="cancellationToken"></param>
        /// <returns>Returns the newly generated API key details wrapped in ApiResponse.</returns>

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> IssueApiKey([FromBody] IssueApiKeyRequestDto apiKeyRequest, CancellationToken cancellationToken)
        {
            var response = await apiKeyService.IssueApiKeyAsync(apiKeyRequest, cancellationToken);
            return OKResponse(response, "OperationSuccess");
        }
    }
}
