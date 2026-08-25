namespace Motor.Inquiry.Application.DTOs.External
{
    public class YaqeenCitizenRequestDto
    {
        public string NationalId { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
    }
}
