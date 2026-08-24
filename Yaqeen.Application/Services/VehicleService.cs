using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Localization;
using Yaqeen.Application.DTOs.Vehicle;
using Yaqeen.Application.Exceptions;
using Yaqeen.Application.Resources;
using Yaqeen.Application.ServiceContracts;
using Yaqeen.Domain.Entities;
using Yaqeen.Domain.RepositoryContracts;

namespace Yaqeen.Application.Services
{
    public class VehicleService(IMapper mapper, IVehicleRepository vehicleRepository,
        IValidator<PlateRequestDto> plateValidator, IValidator<SequenceNumberRequestDto> sequenceNumberValidator, IStringLocalizer<SharedResources> localizer,
        IVehicleLookupCache vehicleLookup) : IVehicleService
    {
        public async Task<VehicleResponseDto> GetVehicleByPlateAsync(PlateRequestDto plateRequest, CancellationToken cancellationToken)
        {
            var validationResult = await plateValidator.ValidateAsync(plateRequest, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
            }

            var vehicle = await vehicleRepository.GetByPlateAsync(plateRequest.PlateNumbers, plateRequest.PlateLetters , cancellationToken) ?? throw new NotFoundException(localizer["VehicleNotFoundByPlate"].Value);
            var vehicleResponse = mapper.Map<VehicleResponseDto>(vehicle) ?? throw new BadRequestException(localizer["FailedToProcessRequest"].Value);

            vehicleResponse.Make = vehicleLookup.GetMakeName(vehicle.MakeId);
            vehicleResponse.Model = vehicleLookup.GetModelName(vehicle.ModelId);

            return vehicleResponse;
        }

        public async Task<VehicleResponseDto> GetVehicleBySequenceNumberAsync(SequenceNumberRequestDto sequenceNumberRequest, CancellationToken cancellationToken)
        {
            var validationResult = await sequenceNumberValidator.ValidateAsync(sequenceNumberRequest, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
            }

            var vehicle = await vehicleRepository.GetBySequenceNumberAsync(sequenceNumberRequest.SequenceNumber, cancellationToken) 
                ?? throw new NotFoundException(localizer["VehicleNotFoundBySequence"].Value);

            var vehicleResponse = mapper.Map<VehicleResponseDto>(vehicle) 
                ?? throw new BadRequestException(localizer["FailedToProcessRequest"].Value);

            vehicleResponse.Make = vehicleLookup.GetMakeName(vehicle.MakeId);
            vehicleResponse.Model = vehicleLookup.GetModelName(vehicle.ModelId);

            return vehicleResponse;
        }
    }
}
