using Yaqeen.Domain.Entities;

namespace Yaqeen.Domain.RepositoryContracts
{
    public interface IApiKeyRepository
    {
        Task AddAsync(ApiKey apiKey, CancellationToken cancellationToken);
        Task<ApiKey?> GetByKeyHashAsync(string keyHash, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
