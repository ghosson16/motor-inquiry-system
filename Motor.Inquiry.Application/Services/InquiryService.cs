using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Motor.Inquiry.Application.DTOs;
using Motor.Inquiry.Application.DTOs.External;
using Motor.Inquiry.Application.Exceptions;
using Motor.Inquiry.Application.Options;
using Motor.Inquiry.Application.Resources;
using Motor.Inquiry.Application.ServiceContracts;


namespace Motor.Inquiry.Application.Services
{
    public class InquiryService(IMapper mapper, IValidator<InquiryRequestDto> validator, IYaqeenGateway yaqeenGatway,
        IMemoryCache cache, ILogger<IInquiryService> logger, IOptions<CacheOptions> cacheOptions, IStringLocalizer<SharedResources> localizer) : IInquiryService
    {

        private readonly CacheOptions _cacheOptions = cacheOptions.Value;

        public async Task<InquiryResponseDto> HandleInquiryAsync(InquiryRequestDto inquiryRequest, CancellationToken cancellationToken)
        {
            var validationResult = await validator.ValidateAsync(inquiryRequest, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
            }

            var yaqeenCitizenRequest = mapper.Map<YaqeenCitizenRequestDto>(inquiryRequest);
            var citizenDetails = await GetCitizenAsync(yaqeenCitizenRequest, cancellationToken);

            YaqeenVehicleResponseDto? vehicleDetails;

            if (!string.IsNullOrEmpty(inquiryRequest.SequenceNumber))
            {
                vehicleDetails = await GetVehicleBySequenceNumberAsync(inquiryRequest.SequenceNumber, cancellationToken);
            }
            else
            {
                vehicleDetails = await GetVehicleByPlateAsync(inquiryRequest.PlateNumbers!, inquiryRequest.PlateLetters!, cancellationToken);
            }

            ValidateOwnership(localizer,citizenDetails, vehicleDetails);

            var inquiryResponse = mapper.Map<InquiryResponseDto>(vehicleDetails);

            return inquiryResponse ?? throw new BadRequestException(localizer["FailedToProcessRequest"].Value);
        }

        private static void ValidateOwnership(IStringLocalizer localizer, YaqeenCitizenResponseDto? citizen, YaqeenVehicleResponseDto? vehicle)
        {
            if (citizen == null || vehicle == null)
            {
                throw new BadRequestException(localizer["FailedToProcessRequest"].Value);
            }

            if (citizen.NationalId != vehicle.OwnerNationalId)
            {
                throw new BadRequestException(localizer["InvalidOwnership"]);
            }
        }

        private async Task<YaqeenCitizenResponseDto?> GetCitizenAsync(YaqeenCitizenRequestDto yaqeenCitizenRequest, CancellationToken cancellationToken)
        {
            var cacheKey = $"YaqeenCitizen:Nationalaiad:{yaqeenCitizenRequest.NationalId}";
            return await GetOrCreateCachedAsync(cacheKey, () => yaqeenGatway.GetCitizenDetailsAsync(yaqeenCitizenRequest, cancellationToken));
        }

        private async Task<YaqeenVehicleResponseDto?> GetVehicleBySequenceNumberAsync(string sequenceNumber, CancellationToken cancellationToken)
        {
            var cacheKey = $"YaqeenVehicle:SequenceNumber:{sequenceNumber}";
            return await GetOrCreateCachedAsync(cacheKey, () => yaqeenGatway.GetVehicleDetailsBySequenceNumberAsync(sequenceNumber, cancellationToken));
        }

        private async Task<YaqeenVehicleResponseDto?> GetVehicleByPlateAsync(string plateNumbers, string plateLetters, CancellationToken cancellationToken)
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