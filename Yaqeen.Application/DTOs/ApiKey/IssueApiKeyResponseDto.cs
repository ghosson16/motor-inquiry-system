namespace Yaqeen.Application.DTOs.ApiKey
{
    public class IssueApiKeyResponseDto
    {
        public string ClientName { get; set; } = string.Empty;
        public string PlaintextKey { get; set; } = string.Empty;
        public DateTime? ExpiresAt { get; set; }
    }
}
