namespace Motor.Inquiry.Domain.Entities
{
    public class InquiryLog
    {
        public Guid Id { get; set; }
        public DateTime CreatedDate { get; set; }

        public Guid CitizenId { get; set; }
        public Citizen Citizen { get; set; } = null!;

        public Guid VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
    }
}
