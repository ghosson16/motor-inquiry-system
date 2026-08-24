using Yaqeen.Domain.Entities;

namespace Yaqeen.Domain.RepositoryContracts
{
    public interface ICitizenRepository
    {
        Task<Citizen?> GetByNationalIdAndBirthDateAsync(string nationalId, DateOnly dateOfBirth, CancellationToken cancellationToken);

        Task<List<Address>?> GetAddressesByNationalIdAsync(string nationalId, CancellationToken cancellationToken);
    }
}
