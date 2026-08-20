using Yaqeen.Application.DTOs.Vehicle;

namespace Yaqeen.Application.ServiceContracts
{
    public interface IVehicleService
    {
        Task<VehicleResponseDto> GetVehicleByPlateAsync(PlateRequestDto vehiclePlateRequest, CancellationToken cancellationToken);
        Task<VehicleResponseDto> GetVehicleBySequenceNumberAsync(SequenceNumberRequestDto sequenceNumbers, CancellationToken cancellationToken);
    }
}
