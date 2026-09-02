namespace Yaqeen.Domain.Entities
{
    public class ApiKey
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string KeyPrefix { get; set; } = default!;
        public string KeyHash { get; set; } = default!;
        public string ClientName { get; set; } = default!;
        public string ClientId { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiresAt { get; set; }

        public bool IsActive =>
            ExpiresAt is null || ExpiresAt > DateTime.UtcNow;
    }
}

