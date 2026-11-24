using Motor.Inquiry.Application.DTOs.InsuranceQuote;
using Motor.Inquiry.Application.ServiceContracts;
using System.Text.Json;

namespace Motor.Inquiry.Infrastructure.MockData
{
    public class MockInsuranceDataService : IMockInsuranceDataService
    {
        private readonly string _mockDataFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MockData", "Companies.json");
        private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public async Task<IEnumerable<InsuranceQuoteResponseDto>> GetCompaniesFromJsonAsync()
        {
            if (!File.Exists(_mockDataFilePath))
            {
                return [];
            }
            var jsonData = await File.ReadAllTextAsync(_mockDataFilePath);
            var companies = JsonSerializer.Deserialize<IEnumerable<InsuranceQuoteResponseDto>>(jsonData, _jsonOptions);

            return companies ?? [];
        }
    }
}
