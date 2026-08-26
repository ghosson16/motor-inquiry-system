using Motor.Inquiry.Domain.Entities;

namespace Motor.Inquiry.Domain.RepositoryContracts
{
    public interface IVehicleRepository : IBaseRepository<Vehicle>
    {
        Task<Vehicle?> GetBySequenceNumberAsync(string sequenceNumber, CancellationToken cancellationToken = default);
        Task<Vehicle?> GetByPlateAsync(string plateNumbers, string plateLetters, CancellationToken cancellationToken = default);

    }
}
