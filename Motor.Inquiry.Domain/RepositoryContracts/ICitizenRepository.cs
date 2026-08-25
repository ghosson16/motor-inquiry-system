using Motor.Inquiry.Domain.Entities;

namespace Motor.Inquiry.Domain.RepositoryContracts
{
    public interface ICitizenRepository
    {
        Task<Citizen?> GetByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default);
        Task AddAsync(Citizen citizen, CancellationToken cancellationToken = default);
        void Update(Citizen citizen);
    }
}
