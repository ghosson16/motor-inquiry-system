namespace Motor.Inquiry.Domain.Entities
{
    public class Address
    {
        public Guid Id { get; set; }
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string BuildingNumber { get; set; } = string.Empty;

        public Guid CitizenId { get; set; }
        public Citizen Citizen { get; set; } = null!;

    }
}
