using Microsoft.EntityFrameworkCore;
using Yaqeen.Domain.Entities;
using Yaqeen.Domain.RepositoryContracts;
using Yaqeen.Infrastructure.AppDb;

namespace Yaqeen.Infrastructure.Repositories
{
    public class ApiKeyRepository(AppDbContext db) : IApiKeyRepository
    {
        public async Task AddAsync(ApiKey apiKey, CancellationToken cancellationToken)
        {
            await db.ApiKeys.AddAsync(apiKey, cancellationToken);
        }

        public async Task<ApiKey?> GetByKeyHashAsync(string keyHash, CancellationToken cancellationToken)
        {
            return await db.ApiKeys
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.KeyHash == keyHash, cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
