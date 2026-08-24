using Microsoft.EntityFrameworkCore;
using Yaqeen.Domain.Entities;
using Yaqeen.Domain.RepositoryContracts;
using Yaqeen.Infrastructure.AppDb;

namespace Yaqeen.Infrastructure.Repositories
{
    public class VehicleRepository(AppDbContext db) : IVehicleRepository
    {
        public async Task<Vehicle?> GetByPlateAsync(string plateNumbers, string PlateLetters, CancellationToken cancellationToken)
        {
            return await db.Vehicles
                .AsNoTracking()
                .FirstOrDefaultAsync(
                v => v.PlateNumbers == plateNumbers
                && v.PlateLetters == PlateLetters,
                cancellationToken);
        }

        public async Task<Vehicle?> GetBySequenceNumberAsync(string sequenceNumber, CancellationToken cancellationToken)
        {
            return await db.Vehicles
                .AsNoTracking()
                .FirstOrDefaultAsync(
                v => v.SequenceNumber == sequenceNumber,
                cancellationToken);
        }
    }
}