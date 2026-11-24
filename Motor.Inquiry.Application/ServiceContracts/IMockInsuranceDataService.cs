using Motor.Inquiry.Application.DTOs.InsuranceQuote;

namespace Motor.Inquiry.Application.ServiceContracts
{
    public interface IMockInsuranceDataService
    {
        Task<IEnumerable<InsuranceQuoteResponseDto>> GetCompaniesFromJsonAsync();
    }
}
