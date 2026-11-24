using Motor.Inquiry.Application.DTOs.InsuranceQuote;
using Motor.Inquiry.Application.ServiceContracts;
using System.Runtime.CompilerServices;

namespace Motor.Inquiry.Application.Services
{
    public class InsuranceQuoteService(IMockInsuranceDataService mockDataService) : IInsuranceQuoteService
    {
        public async IAsyncEnumerable<InsuranceQuoteResponseDto> GetQuotesByTypeAsync(InsuranceQuoteRequestDto request, [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var quotes = await mockDataService.GetCompaniesFromJsonAsync();

            foreach (var quote in quotes.Where(q => q.InsuranceType == request.InsuranceType))
            {
                cancellationToken.ThrowIfCancellationRequested();
                await Task.Delay(Random.Shared.Next(300, 1500), cancellationToken);
                yield return quote;
            }

        }
    }
}
