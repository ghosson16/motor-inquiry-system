using Microsoft.EntityFrameworkCore;
using Motor.Inquiry.Domain.Entities;
using Motor.Inquiry.Domain.RepositoryContracts;
using Motor.Inquiry.Infrastructure.AppDb;

namespace Motor.Inquiry.Infrastructure.Repositories
{
    public class CitizenRepository(AppDbContext dbContext) : BaseRepository<Citizen>(dbContext), ICitizenRepository
    {
        public async Task<Citizen?> GetByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.Addresses)
                .FirstOrDefaultAsync(c => c.NationalId == nationalId, cancellationToken);
        }

    }
}
