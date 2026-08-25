using Motor.Inquiry.Application.DTOs.External;

namespace Motor.Inquiry.Application.ServiceContracts
{
    public interface IYaqeenCacheService
    {
        Task<YaqeenCitizenResponseDto?> GetCitizenAsync(YaqeenCitizenRequestDto yaqeenCitizenRequest, CancellationToken cancellationToken);
        Task<YaqeenVehicleResponseDto?> GetVehicleByPlateAsync(string plateNumbers, string plateLetters, CancellationToken cancellationToken);
        Task<YaqeenVehicleResponseDto?> GetVehicleBySequenceNumberAsync(string sequenceNumber, CancellationToken cancellationToken);
    }
}