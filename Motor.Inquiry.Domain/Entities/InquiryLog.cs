namespace Motor.Inquiry.Domain.Entities
{
    public class InquiryLog
    {
        public Guid Id { get; set; }
        public DateTime CreatedDate { get; set; }

        public string NationalId { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public string? SequenceNumber { get; set; }
        public string? PlateNumbers { get; set; }
        public string? PlateLetters { get; set; }

        public Guid CitizenId { get; set; }
        public Citizen Citizen { get; set; } = null!;

        public Guid VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
    }
}
