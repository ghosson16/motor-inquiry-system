using Microsoft.EntityFrameworkCore;
using Yaqeen.Domain.Entities;
using Yaqeen.Domain.RepositoryContracts;
using Yaqeen.Infrastructure.AppDb;

namespace Yaqeen.Infrastructure.Repositories
{
    public class CitizenRepository(AppDbContext db) : ICitizenRepository
    {
        public async Task<Citizen?> GetByNationalIdAndBirthDateAsync(Citizen citizen, CancellationToken cancellationToken)
        {
            return await db.Citizens
                .AsNoTracking()
                .FirstOrDefaultAsync(
                c => c.NationalId == citizen.NationalId 
                && c.DateOfBirth == citizen.DateOfBirth, 
                cancellationToken);
        }
    }
}
