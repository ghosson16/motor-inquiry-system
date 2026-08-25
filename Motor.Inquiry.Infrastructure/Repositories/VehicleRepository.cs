using Microsoft.EntityFrameworkCore;
using Motor.Inquiry.Domain.Entities;
using Motor.Inquiry.Domain.RepositoryContracts;
using Motor.Inquiry.Infrastructure.AppDb;

namespace Motor.Inquiry.Infrastructure.Repositories
{
    public class VehicleRepository(AppDbContext dbContext) : IVehicleRepository
    {
        public async Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken = default)
        {
            await dbContext.Vehicles.AddAsync(vehicle, cancellationToken);
        }

        public async Task<Vehicle?> GetByPlateAsync(string plateNumbers, string plateLetters, CancellationToken cancellationToken = default)
        {
            return await dbContext.Vehicles
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.PlateNumbers == plateNumbers &&
                v.PlateLetters == plateLetters, cancellationToken);
        }

        public async Task<Vehicle?> GetBySequenceNumberAsync(string sequenceNumber, CancellationToken cancellationToken = default)
        {
            return await dbContext.Vehicles
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.SequenceNumber == sequenceNumber, cancellationToken);
        }

        public void Update(Vehicle vehicle)
        {
            dbContext.Vehicles.Update(vehicle);
        }
    }
}
