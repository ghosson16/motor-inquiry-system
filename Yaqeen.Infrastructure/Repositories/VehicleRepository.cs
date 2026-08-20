using Microsoft.EntityFrameworkCore;
using Yaqeen.Domain.Entities;
using Yaqeen.Domain.RepositoryContracts;
using Yaqeen.Infrastructure.AppDb;

namespace Yaqeen.Infrastructure.Repositories
{
    public class VehicleRepository(AppDbContext db) : IVehicleRepository
    {
        public async Task<Vehicle?> GetByPlateAsync(Vehicle vehicle, CancellationToken cancellationToken)
        {
            return await db.Vehicles
                .AsNoTracking()
                .FirstOrDefaultAsync(
                v => v.PlateNumbers == vehicle.PlateNumbers
                && v.PlateLetters == vehicle.PlateLetters,
                cancellationToken);
        }

        public async Task<Vehicle?> GetBySequenceNumberAsync(Vehicle vehicle, CancellationToken cancellationToken)
        {
            return await db.Vehicles
                .AsNoTracking()
                .FirstOrDefaultAsync(
                v => v.SequenceNumber == vehicle.SequenceNumber,
                cancellationToken);
        }
    }
}