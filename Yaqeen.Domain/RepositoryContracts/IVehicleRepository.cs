using Yaqeen.Domain.Entities;

namespace Yaqeen.Domain.RepositoryContracts
{
    public interface IVehicleRepository
    {
        Task<Vehicle?> GetBySequenceNumberAsync(Vehicle vehicle, CancellationToken cancellationToken);
        Task<Vehicle?> GetByPlateAsync(Vehicle vehicle, CancellationToken cancellationToken);

    }
}
