namespace Yaqeen.Application.DTOs.Vehicle
{
    /// <summary>
    /// Repesents the vehicle inquiry details returned in response
    /// </summary>
    public class VehicleResponseDto
    {
        public string SequenceNumber { get; set; } = string.Empty;
        public string PlateNumbers { get; set; } = string.Empty;
        public string PlateLetters { get; set; } = string.Empty; 
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int ModelYear { get; set; }
        public string Color { get; set; } = string.Empty;
        public string ChassisNumber { get; set; } = string.Empty;
        public string OwnerNationalId { get; set; } = string.Empty;
    }
}
