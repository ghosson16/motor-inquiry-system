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
        IValidator<PlateRequestDto> plateValidator, IValidator<SequenceNumberRequestDto> sequenceNumberValidator, IStringLocalizer<SharedResources> localizer) : IVehicleService
    {
        public async Task<VehicleResponseDto> GetVehicleByPlateAsync(PlateRequestDto plateRequest, CancellationToken cancellationToken)
        {
            var validationResult = await plateValidator.ValidateAsync(plateRequest, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
            }

            var vehicle = await vehicleRepository.GetByPlateAsync(mapper.Map<Vehicle>(plateRequest), cancellationToken) ?? throw new NotFoundException(localizer["VehicleNotFoundByPlate"].Value);
            var vehicleResponse = mapper.Map<VehicleResponseDto>(vehicle) ?? throw new BadRequestException(localizer["FailedToProcessRequest"].Value);

            return vehicleResponse;
        }

        public async Task<VehicleResponseDto> GetVehicleBySequenceNumberAsync(SequenceNumberRequestDto sequenceNumber, CancellationToken cancellationToken)
        {
            var validationResult = await sequenceNumberValidator.ValidateAsync(sequenceNumber, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
            }

            var vehicle = await vehicleRepository.GetBySequenceNumberAsync(mapper.Map<Vehicle>(sequenceNumber), cancellationToken) 
                ?? throw new NotFoundException(localizer["VehicleNotFoundBySequence"].Value);

            var vehicleResponse = mapper.Map<VehicleResponseDto>(vehicle) 
                ?? throw new BadRequestException(localizer["FailedToProcessRequest"].Value);

            return vehicleResponse;
        }
    }
}
