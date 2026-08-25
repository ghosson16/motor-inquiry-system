using Motor.Inquiry.Application.DTOs.External;

namespace Motor.Inquiry.Application.ServiceContracts
{
    public interface IInquiryPersistenceService
    {
        Task SaveInquiryToDbAsync(YaqeenCitizenResponseDto citizenDetails, YaqeenVehicleResponseDto vehicleDetails, CancellationToken cancellationToken);
    }
}