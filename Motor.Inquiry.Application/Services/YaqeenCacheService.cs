using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Motor.Inquiry.Application.DTOs.External;
using Motor.Inquiry.Application.Options;
using Motor.Inquiry.Application.ServiceContracts;

namespace Motor.Inquiry.Application.Services
{
    public class YaqeenCacheService(IYaqeenGateway yaqeenGatway,
        IMemoryCache cache, ILogger<IInquiryService> logger, IOptions<CacheOptions> cacheOptions) : IYaqeenCacheService
    {
        private readonly CacheOptions _cacheOptions = cacheOptions.Value;

        public async Task<YaqeenCitizenResponseDto?> GetCitizenAsync(YaqeenCitizenRequestDto yaqeenCitizenRequest, CancellationToken cancellationToken)
        {
            var cacheKey = $"YaqeenCitizen:Nationalaiad:{yaqeenCitizenRequest.NationalId}";
            return await GetOrCreateCachedAsync(cacheKey, async () =>
            {
                var citizen = await yaqeenGatway.GetCitizenDetailsAsync(yaqeenCitizenRequest, cancellationToken);
                var addresss = await yaqeenGatway.GetAddressesAsync(yaqeenCitizenRequest.NationalId, cancellationToken);
                citizen.Addresses = addresss;

                return citizen;
            });
        }
        public async Task<YaqeenVehicleResponseDto?> GetVehicleBySequenceNumberAsync(string sequenceNumber, CancellationToken cancellationToken)
        {
            var cacheKey = $"YaqeenVehicle:SequenceNumber:{sequenceNumber}";
            return await GetOrCreateCachedAsync(cacheKey, () => yaqeenGatway.GetVehicleDetailsBySequenceNumberAsync(sequenceNumber, cancellationToken));
        }
        public async Task<YaqeenVehicleResponseDto?> GetVehicleByPlateAsync(string plateNumbers, string plateLetters, CancellationToken cancellationToken)
        {
            var cacheKey = $"YaqeenVehicle:Plate:{plateNumbers}_{plateLetters}";
            return await GetOrCreateCachedAsync(cacheKey, () => yaqeenGatway.GetVehicleDetailsByPlateAsync(plateNumbers, plateLetters, cancellationToken));
        }
        private async Task<T?> GetOrCreateCachedAsync<T>(string cacheKey, Func<Task<T>> factory)
        {
            return await cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                entry.SetSlidingExpiration(TimeSpan.FromSeconds(_cacheOptions.SlidingExpirationInSeconds))
                     .SetAbsoluteExpiration(TimeSpan.FromMinutes(_cacheOptions.AbsoluteExpirationInMinutes));

                if (logger.IsEnabled(LogLevel.Information))
                {
                    logger.LogInformation("Cache miss for key: {CacheKey}. Fetching from Yaqeen API.", cacheKey);
                }

                return await factory();
            });
        }
    }
}
