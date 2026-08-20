using Yaqeen.Domain.Enums;

namespace Yaqeen.Application.DTOs.Citizen
{
    /// <summary>
    /// Repesents the vaildated citizen details returned in response
    /// </summary>
    public class CitizenResponseDto
    {
        public string NationalId { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string FullName { get; set; } = string.Empty;
        public GenderOptions Gender { get; set; }
        public string Nationality { get; set; } = string.Empty;
    }
}
