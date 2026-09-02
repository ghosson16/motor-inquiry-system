using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yaqeen.Application.DTOs.ApiKey;
using Yaqeen.Application.ServiceContracts;

namespace Yaqeen.API.Controllers
{
    public class ApiKeyController(IApiKeyService apiKeyService) : BaseController
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> IssueApiKey([FromBody] IssueApiKeyRequestDto request, CancellationToken cancellationToken)
        {
            var response = await apiKeyService.IssueApiKeyAsync(request, cancellationToken);
            return OKResponse(response, "OperationSuccess");
        }
    }
}
