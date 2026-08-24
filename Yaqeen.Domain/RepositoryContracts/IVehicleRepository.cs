using Yaqeen.Domain.Entities;

namespace Yaqeen.Domain.RepositoryContracts
{
    public interface IVehicleRepository
    {
        Task<Vehicle?> GetBySequenceNumberAsync(string sequenceNumber, CancellationToken cancellationToken);
        Task<Vehicle?> GetByPlateAsync(string plateNumbers, string PlateLetters, CancellationToken cancellationToken);

    }
}
