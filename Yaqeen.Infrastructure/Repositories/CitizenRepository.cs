using Microsoft.EntityFrameworkCore;
using Yaqeen.Domain.Entities;
using Yaqeen.Domain.RepositoryContracts;
using Yaqeen.Infrastructure.AppDb;

namespace Yaqeen.Infrastructure.Repositories
{
    public class CitizenRepository(AppDbContext db) : ICitizenRepository
    {
       
        public async Task<Citizen?> GetByNationalIdAndBirthDateAsync(string nationalId, DateOnly dateOfBirth, CancellationToken cancellationToken)
        {
            return await db.Citizens
                .AsNoTracking()
                .FirstOrDefaultAsync(
                c => c.NationalId == nationalId
                && c.DateOfBirth == dateOfBirth,
                cancellationToken);
        }

        public async Task<List<Address>?> GetAddressesByNationalIdAsync(string nationalId, CancellationToken cancellationToken)
        {
            return await db.Addresses
                .AsNoTracking()
                .Where(a => a.Citizen.NationalId == nationalId)
                .ToListAsync(cancellationToken);
        }
    }
}
