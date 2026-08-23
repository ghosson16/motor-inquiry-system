namespace Motor.Inquiry.Domain.Entities
{
    public class Vehicle
    {
        public Guid Id { get; set; }
        public string SequenceNumber { get; set; } = string.Empty;
        public string PlateNumbers { get; set; } = string.Empty;
        public string PlateLetters { get; set; } = string.Empty;

        public int MakeId { get; set; }
        public VehicleMake Make { get; set; } = null!;

        public int ModelId { get; set; }
        public VehicleModel Model { get; set; } = null!;

        public int ModelYear { get; set; }
        public string Color { get; set; } = string.Empty;
        public string ChassisNumber { get; set; } = string.Empty;

        public DateTime LastUpdateDate { get; set; } = DateTime.UtcNow;
    }
}
