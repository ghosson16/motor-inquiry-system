using System;
using System.Collections.Generic;
using System.Text;

namespace Motor.Inquiry.Application.DTOs
{
    /// <summary>
    /// Repesents the inquiry details returned in response.    
    /// </summary>
    public class InquiryResponseDto
    {
        public CitizenDto Citizen { get; set; } = new();
        public List<AddressDto> Addresses { get; set; } = [];
        public VehicleDto Vehicle { get; set; } = new();

    }

    public class CitizenDto
    {
        public string NationalId { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
    }

    public class AddressDto
    {
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string BuildingNumber { get; set; } = string.Empty;
    }

    public class VehicleDto
    {
        public string SequenceNumber { get; set; } = string.Empty;
        public string PlateNumbers { get; set; } = string.Empty;
        public string PlateLetters { get; set; } = string.Empty;
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int ModelYear { get; set; }
        public string Color { get; set; } = string.Empty;
        public string ChassisNumber { get; set; } = string.Empty;
    }
}
