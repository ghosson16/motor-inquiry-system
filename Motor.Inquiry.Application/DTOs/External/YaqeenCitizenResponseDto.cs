namespace Motor.Inquiry.Application.DTOs.External
{
    public class YaqeenCitizenResponseDto
    {
        public string NationalId { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
    }
}
