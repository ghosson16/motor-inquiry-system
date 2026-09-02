namespace Yaqeen.Application.DTOs.ApiKey
{
    public class ApiKeyValidationResult
    {
        public bool IsValid { get; set; }
        public string? Reason { get; set; }
        public Guid? KeyId { get; set; }
        public string? Name { get; set; }
        public string? OwnerId { get; set; }
        public string? Prefix { get; set; }

        public static ApiKeyValidationResult Valid(Guid keyId, string name, string ownerId, string prefix) =>
            new()
            {
                IsValid = true,
                KeyId = keyId,
                Name = name,
                OwnerId = ownerId,
                Prefix = prefix
            };

        public static ApiKeyValidationResult Invalid(string reason , string? Prefix = null) =>
            new()
            {
                IsValid = false,
                Reason = reason,
                Prefix = Prefix
            };
    }
}
