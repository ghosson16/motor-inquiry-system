using Microsoft.EntityFrameworkCore;
using Motor.Inquiry.Domain.Entities;
using Motor.Inquiry.Domain.RepositoryContracts;
using Motor.Inquiry.Infrastructure.AppDb;

namespace Motor.Inquiry.Infrastructure.Repositories
{
    public class VehicleRepository(AppDbContext dbContext) : BaseRepository<Vehicle>(dbContext), IVehicleRepository
    {
        public async Task<Vehicle?> GetByPlateAsync(string plateNumbers, string plateLetters, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .FirstOrDefaultAsync(v => v.PlateNumbers == plateNumbers &&
                v.PlateLetters == plateLetters, cancellationToken);
        }

        public async Task<Vehicle?> GetBySequenceNumberAsync(string sequenceNumber, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .FirstOrDefaultAsync(v => v.SequenceNumber == sequenceNumber, cancellationToken);
        }
    }
}
