using Yaqeen.Domain.Entities;

namespace Yaqeen.Domain.RepositoryContracts
{
    public interface ICitizenRepository
    {
        Task<Citizen?> GetByNationalIdAndBirthDateAsync(Citizen citizen, CancellationToken cancellationToken);
    }
}
