using Yaqeen.Application.DTOs.ApiKey;

namespace Yaqeen.Application.ServiceContracts
{
    public interface IApiKeyService
    {
        Task<IssueApiKeyResponseDto> IssueApiKeyAsync(IssueApiKeyRequestDto issueApiKeyRequest, CancellationToken cancellationToken = default);
        Task<ApiKeyValidationResult> ValidateAsync(string plaintextKey, CancellationToken cancellationToken = default);
    }
}
