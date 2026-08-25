using AutoMapper;
using Microsoft.Extensions.Logging;
using Motor.Inquiry.Application.DTOs.External;
using Motor.Inquiry.Application.ServiceContracts;
using Motor.Inquiry.Domain.Entities;
using Motor.Inquiry.Domain.RepositoryContracts;

namespace Motor.Inquiry.Application.Services
{
    public class InquiryPersistenceService(IMapper mapper, ILogger<InquiryPersistenceService> logger,
        ICitizenRepository citizenRepository, IVehicleRepository vehicleRepository, IInquiryLogRepository inquiryLogRepository) : IInquiryPersistenceService
    {

        public async Task SaveInquiryToDbAsync(
            YaqeenCitizenResponseDto citizenDetails,
            YaqeenVehicleResponseDto vehicleDetails,
            CancellationToken cancellationToken)
        {
            var citizen = await UpsertCitizenAsync(citizenDetails, cancellationToken);
            var vehicle = await UpsertVehicleAsync(vehicleDetails, cancellationToken);

            await UpsertInquiryLogAsync(citizen, vehicle, cancellationToken);
            await inquiryLogRepository.SaveChangeAsync(cancellationToken);
        }

        private async Task<Citizen> UpsertCitizenAsync(YaqeenCitizenResponseDto citizenDetails, CancellationToken cancellationToken)
        {
            var existingCitizen = await citizenRepository.GetByNationalIdAsync(citizenDetails.NationalId, cancellationToken);
            if (existingCitizen is null)
            {
                var newCitizen = mapper.Map<Citizen>(citizenDetails);
                await citizenRepository.AddAsync(newCitizen, cancellationToken);
                return newCitizen;
            }

            mapper.Map(citizenDetails, existingCitizen);

            if (citizenDetails.Addresses != null && citizenDetails.Addresses.Count != 0)
            {
                existingCitizen.Addresses.Clear();
                foreach (var addressDto in citizenDetails.Addresses)
                {
                    var address = mapper.Map<Address>(addressDto);
                    existingCitizen.Addresses.Add(address);
                }
            }

            citizenRepository.Update(existingCitizen);
            return existingCitizen;
        }

        private async Task<Vehicle> UpsertVehicleAsync(YaqeenVehicleResponseDto vehicleDetails, CancellationToken cancellationToken)
        {
            Vehicle? existingVehicle = null;
            if (!string.IsNullOrEmpty(vehicleDetails.SequenceNumber))
            {
                existingVehicle = await vehicleRepository.GetBySequenceNumberAsync(vehicleDetails.SequenceNumber, cancellationToken);
            }
            else if (!string.IsNullOrEmpty(vehicleDetails.PlateNumbers) && !string.IsNullOrEmpty(vehicleDetails.PlateLetters))
            {
                existingVehicle = await vehicleRepository.GetByPlateAsync(vehicleDetails.PlateNumbers, vehicleDetails.PlateLetters, cancellationToken);
            }

            if (existingVehicle is null)
            {
                var newVehicle = mapper.Map<Vehicle>(vehicleDetails);
                await vehicleRepository.AddAsync(newVehicle, cancellationToken);
                return newVehicle;
            }
            mapper.Map(vehicleDetails, existingVehicle);
            vehicleRepository.Update(existingVehicle);
            return existingVehicle;
        }

        private async Task UpsertInquiryLogAsync(
            Citizen citizen,
            Vehicle vehicle,
            CancellationToken cancellationToken)
        {
            var existingInquiryLog = await inquiryLogRepository.GetByCitizenAndVehicleIdAsync(citizen.Id, vehicle.Id, cancellationToken);
            if (existingInquiryLog is null)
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
                await inquiryLogRepository.AddAsync(newInquiryLog, cancellationToken);
            }
            else
            {
                existingInquiryLog.CreatedDate = DateTime.UtcNow;
                inquiryLogRepository.UpdateAsync(existingInquiryLog);
            }
        }
    }
}
