using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Motor.Inquiry.Application.DTOs.External;
using Motor.Inquiry.Application.DTOs.Inquiry;
using Motor.Inquiry.Application.Exceptions;
using Motor.Inquiry.Application.Options;
using Motor.Inquiry.Application.Resources;
using Motor.Inquiry.Application.ServiceContracts;
using Motor.Inquiry.Domain.Entities;
using Motor.Inquiry.Domain.RepositoryContracts;


namespace Motor.Inquiry.Application.Services
{
    public class InquiryService(IMapper mapper, IValidator<InquiryRequestDto> validator, ILogger<IInquiryService> logger, IOptions<InquiryOptions> inquiryOptions, IStringLocalizer<SharedResources> localizer,
       IYaqeenCacheService yaqeenCacheService, IInquiryPersistenceService inquiryPersistenceService, IInquiryLogRepository inquiryLogRepository,
       IVehicleLookupCache vehicleLookup) : IInquiryService
    {
        private readonly InquiryOptions _inquiryOptions = inquiryOptions.Value;

        public async Task<InquiryResponseDto> HandleInquiryAsync(InquiryRequestDto inquiryRequest, CancellationToken cancellationToken)
        {
            var validationResult = await validator.ValidateAsync(inquiryRequest, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
            }

            var existingInquiry = await inquiryLogRepository.GetRecentInquiryAsync(inquiryRequest.NationalId, inquiryRequest.SequenceNumber,
                inquiryRequest.PlateNumbers, inquiryRequest.PlateLetters, cancellationToken);

            if (existingInquiry is not null && existingInquiry.CreatedDate >= DateTime.UtcNow.AddDays(-_inquiryOptions.LogRetentionDays))
            {
                if (logger.IsEnabled(LogLevel.Information))
                    logger.LogInformation("Valid inquiry record retrieved from the database for Citizen NationalId: {NationalId} and Vehicle SequenceNumber: {SequenceNumber}",
                        existingInquiry.NationalId, existingInquiry.SequenceNumber);

                ValidateOwnership(localizer, existingInquiry.NationalId, existingInquiry.Vehicle.OwnerNationalId);

                var mappedInquiry = mapper.Map<InquiryResponseDto>(existingInquiry);

                mappedInquiry.Vehicle.Make = vehicleLookup.GetMakeName(existingInquiry.Vehicle.MakeId);
                mappedInquiry.Vehicle.Model = vehicleLookup.GetModelName(existingInquiry.Vehicle.MakeId);
                return mappedInquiry ?? throw new BadRequestException(localizer["FailedToProcessRequest"].Value);
            }

            var yaqeenCitizenRequest = mapper.Map<YaqeenCitizenRequestDto>(inquiryRequest);
            var citizenDetails = await yaqeenCacheService.GetCitizenAsync(yaqeenCitizenRequest, cancellationToken) ?? throw new BadRequestException(localizer["FailedToProcessRequest"].Value);


            YaqeenVehicleResponseDto? vehicleDetails;

            if (!string.IsNullOrEmpty(inquiryRequest.SequenceNumber))
            {
                vehicleDetails = await yaqeenCacheService.GetVehicleBySequenceNumberAsync(inquiryRequest.SequenceNumber, cancellationToken) ?? throw new BadRequestException(localizer["FailedToProcessRequest"].Value);
                ;
            }
            else
            {
                vehicleDetails = await yaqeenCacheService.GetVehicleByPlateAsync(inquiryRequest.PlateNumbers!, inquiryRequest.PlateLetters!, cancellationToken) ?? throw new BadRequestException(localizer["FailedToProcessRequest"].Value);
                
            }

            ValidateOwnership(localizer, citizenDetails.NationalId, vehicleDetails.OwnerNationalId);

            var inquiryLog = await inquiryPersistenceService.SaveInquiryToDbAsync(citizenDetails!, vehicleDetails!, cancellationToken);

            var inquiryResponse = mapper.Map<InquiryResponseDto>(inquiryLog);

            inquiryResponse.Vehicle.Make = vehicleLookup.GetMakeName(inquiryLog.Vehicle.MakeId);
            inquiryResponse.Vehicle.Model = vehicleLookup.GetModelName(inquiryLog.Vehicle.MakeId);

            return inquiryResponse ?? throw new BadRequestException(localizer["FailedToProcessRequest"].Value);
        }

        private static void ValidateOwnership(IStringLocalizer localizer, string nationalId, string ownerNationalId)
        {
            if (nationalId != ownerNationalId)
            {
                throw new BadRequestException(localizer["InvalidOwnership"]);
            }
        }
    }
}