using System;
using System.Collections.Generic;
using System.Text;

namespace Motor.Inquiry.Application.DTOs
{
    /// <summary>
    /// Repesents the vehicle inquiry details returned in response.    
    /// </summary>
    public class InquiryResponseDto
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
