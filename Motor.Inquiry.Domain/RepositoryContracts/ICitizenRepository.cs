using Motor.Inquiry.Domain.Entities;

namespace Motor.Inquiry.Domain.RepositoryContracts
{
    public interface ICitizenRepository : IBaseRepository<Citizen>
    {
        Task<Citizen?> GetByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default);
    }
}
