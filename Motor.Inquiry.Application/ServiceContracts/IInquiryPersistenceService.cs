using Motor.Inquiry.Application.DTOs.External;
using Motor.Inquiry.Domain.Entities;

namespace Motor.Inquiry.Application.ServiceContracts
{
    public interface IInquiryPersistenceService
    {
        Task<InquiryLog> SaveInquiryToDbAsync(YaqeenCitizenResponseDto citizenDetails, YaqeenVehicleResponseDto vehicleDetails, CancellationToken cancellationToken);
    }
}