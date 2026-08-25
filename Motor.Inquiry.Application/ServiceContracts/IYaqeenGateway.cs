using Motor.Inquiry.Application.DTOs;
using Motor.Inquiry.Application.DTOs.External;

namespace Motor.Inquiry.Application.ServiceContracts
{
    public interface IYaqeenGateway
    {
        Task<YaqeenCitizenResponseDto> GetCitizenDetailsAsync(YaqeenCitizenRequestDto yaqeenCitizenRequest, CancellationToken cancellationToken);
        Task<List<YaqeenAddressResponseDto>> GetAddressesAsync(string nationalId, CancellationToken cancellationToken);
        Task<YaqeenVehicleResponseDto> GetVehicleDetailsBySequenceNumberAsync(string sequenceNumber, CancellationToken cancellationToken);
        Task<YaqeenVehicleResponseDto> GetVehicleDetailsByPlateAsync(string plateNumbers,string plateLetters, CancellationToken cancellationToken);

    }
}
