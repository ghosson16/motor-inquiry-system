using AutoMapper;
using Microsoft.Extensions.Logging;
using Motor.Inquiry.Application.DTOs.External;
using Motor.Inquiry.Application.ServiceContracts;
using Motor.Inquiry.Domain.Entities;
using Motor.Inquiry.Domain.RepositoryContracts;

namespace Motor.Inquiry.Application.Services
{
    public class InquiryPersistenceService(IMapper mapper, ILogger<InquiryPersistenceService> logger,
        ICitizenRepository citizenRepository, IVehicleRepository vehicleRepository, IInquiryLogRepository inquiryLogRepository,
        IVehicleLookupCache vehicleLookup) : IInquiryPersistenceService
    {

        public async Task<InquiryLog> SaveInquiryToDbAsync(
            YaqeenCitizenResponseDto citizenDetails,
            YaqeenVehicleResponseDto vehicleDetails,
            CancellationToken cancellationToken)
        {
            var citizen = await UpsertCitizenAsync(citizenDetails, cancellationToken);
            var vehicle = await UpsertVehicleAsync(vehicleDetails, cancellationToken);

            var inqueryLog = await UpsertInquiryLogAsync(citizen, vehicle, cancellationToken);

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Inquiry data saved to the database for Citizen NationalId: {NationalId} and Vehicle SequenceNumber: {SequenceNumber}",
                    citizen.NationalId, vehicle.SequenceNumber);

            await inquiryLogRepository.SaveChangeAsync(cancellationToken);

            return inqueryLog;
        }

        private async Task<Citizen> UpsertCitizenAsync(YaqeenCitizenResponseDto citizenDetails, CancellationToken cancellationToken)
        {
            var mappedCitizen = mapper.Map<Citizen>(citizenDetails);

            return await citizenRepository.UpsertAsync(
                getExistingFunc: async () => await citizenRepository.GetByNationalIdAsync(citizenDetails.NationalId, cancellationToken),
                entityToMap: mappedCitizen,
                CustomUpdate: (existingCitizen) =>
                {
                    if (citizenDetails.Addresses != null && citizenDetails.Addresses.Count != 0)
                    {
                        existingCitizen.Addresses.Clear();
                        foreach (var addressDto in citizenDetails.Addresses)
                        {
                            var address = mapper.Map<Address>(addressDto);
                            existingCitizen.Addresses.Add(address);
                        }
                    }
                },
                cancellationToken: cancellationToken);
        }

        private async Task<Vehicle> UpsertVehicleAsync(YaqeenVehicleResponseDto vehicleDetails, CancellationToken cancellationToken)
        {
            var mappedVehicle = mapper.Map<Vehicle>(vehicleDetails);

            if (!string.IsNullOrEmpty(vehicleDetails.Make) && !string.IsNullOrEmpty(vehicleDetails.Model))
            {
                var makeId = vehicleLookup.GetOrCreateMakeId(vehicleDetails.Make);
                var modelId = vehicleLookup.GetOrCreateModelId(vehicleDetails.Model, makeId);

                mappedVehicle.MakeId = makeId;
                mappedVehicle.ModelId = modelId;
            }


            return await vehicleRepository.UpsertAsync(
                getExistingFunc: async () =>
                {
                    if (!string.IsNullOrEmpty(vehicleDetails.SequenceNumber))
                    {
                        return await vehicleRepository.GetBySequenceNumberAsync(vehicleDetails.SequenceNumber, cancellationToken);
                    }
                    else
                    {
                        return await vehicleRepository.GetByPlateAsync(vehicleDetails.PlateNumbers, vehicleDetails.PlateLetters, cancellationToken);
                    }
                },
                entityToMap: mappedVehicle,
                CustomUpdate: null,
                cancellationToken: cancellationToken);
        }

        private async Task<InquiryLog> UpsertInquiryLogAsync(
            Citizen citizen,
            Vehicle vehicle,
            CancellationToken cancellationToken)
        {
            var newInquiryLog = new InquiryLog
            {
                CitizenId = citizen.Id,
                VehicleId = vehicle.Id,
                NationalId = citizen.NationalId,
                DateOfBirth = citizen.DateOfBirth,
                SequenceNumber = vehicle.SequenceNumber,
                PlateNumbers = vehicle.PlateNumbers,
                PlateLetters = vehicle.PlateLetters,
                CreatedDate = DateTime.UtcNow
            };

            return await inquiryLogRepository.UpsertAsync(
                getExistingFunc: async () => await inquiryLogRepository.GetByCitizenAndVehicleIdAsync(citizen.Id, vehicle.Id, cancellationToken),
                entityToMap: newInquiryLog,
                CustomUpdate: (existingInquiryLog) =>
                {
                    existingInquiryLog.CreatedDate = DateTime.UtcNow;
                },
                cancellationToken: cancellationToken);
        }
    }
}
