using Motor.Inquiry.Domain.Enums;

namespace Motor.Inquiry.Application.DTOs.InsuranceQuote
{
    public class InsuranceQuoteResponseDto
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public InsuranceType InsuranceType { get; set; }
        public decimal Price { get; set; }
    }
}
