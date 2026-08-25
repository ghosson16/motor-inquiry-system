using Microsoft.EntityFrameworkCore;
using Motor.Inquiry.Domain.Entities;
using Motor.Inquiry.Domain.RepositoryContracts;
using Motor.Inquiry.Infrastructure.AppDb;

namespace Motor.Inquiry.Infrastructure.Repositories
{
    public class CitizenRepository(AppDbContext dbContext) : ICitizenRepository
    {
        public async Task AddAsync(Citizen citizen, CancellationToken cancellationToken = default)
        {
            await dbContext.Citizens.AddAsync(citizen, cancellationToken);
        }

        public async Task<Citizen?> GetByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default)
        {
            return await dbContext.Citizens
                .AsNoTracking()
                .Include(c => c.Addresses)
                .FirstOrDefaultAsync(c => c.NationalId == nationalId, cancellationToken);
        }

        public void Update(Citizen citizen)
        {
            dbContext.Citizens.Update(citizen);
        }
    }
}
