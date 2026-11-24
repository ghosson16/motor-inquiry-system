using Motor.Inquiry.Application.DTOs.InsuranceQuote;

namespace Motor.Inquiry.Application.ServiceContracts
{
    public interface IInsuranceQuoteService
    {
        IAsyncEnumerable<InsuranceQuoteResponseDto> GetQuotesByTypeAsync(InsuranceQuoteRequestDto request, CancellationToken cancellationToken = default);
    }
}
