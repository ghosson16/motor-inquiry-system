namespace Yaqeen.Application.DTOs.ApiKey
{

    public class IssueApiKeyRequestDto
    {
        /// <summary>
        /// The name of the client requesting the API key.
        /// </summary>
        /// <example>client App</example>
        public string ClientName { get; set; } = string.Empty;

        /// <summary>
        /// The unique identifier of the client requesting the API key.
        /// </summary>
        /// <example>client-123</example>
        public string ClientId { get; set; } = string.Empty;

        /// <summary>
        /// The number of days until the API key expires. If not provided, the API key will not have an expiration date.
        /// </summary>
        /// <example>30</example>
        public int? ExpiratinDays { get; set; }
    }
}
