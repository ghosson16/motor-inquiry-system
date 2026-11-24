using Motor.Inquiry.Domain.Enums;

namespace Motor.Inquiry.Application.DTOs.InsuranceQuote
{
    public class InsuranceQuoteRequestDto
    {
        public string SequenceNumber { get; set; } = string.Empty;
        public InsuranceType InsuranceType { get; set; }

    }
}
