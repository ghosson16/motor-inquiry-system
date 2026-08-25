using Microsoft.EntityFrameworkCore;
using Motor.Inquiry.Domain.Entities;
using Motor.Inquiry.Domain.RepositoryContracts;
using Motor.Inquiry.Infrastructure.AppDb;

namespace Motor.Inquiry.Infrastructure.Repositories
{
    public class InquiryLogRepository(AppDbContext dbContext) : IInquiryLogRepository
    {
        public async Task AddAsync(InquiryLog inquiryLog, CancellationToken cancellationToken = default)
        {
            await dbContext.InquiryLogs.AddAsync(inquiryLog, cancellationToken);
        }

        public async Task<InquiryLog?> GetRecentInquiryAsync(string nationalId, string? sequenceNumber, string? plateNumbers, string? plateLetters, CancellationToken cancellationToken = default)
        {
            return await dbContext.InquiryLogs
                .AsNoTracking()
                .Include(x => x.Citizen)
                     .ThenInclude(x => x.Addresses)
                .Include(x => x.Vehicle)
                .FirstOrDefaultAsync(x => x.NationalId == nationalId &&
                (!string.IsNullOrEmpty(x.SequenceNumber) && x.SequenceNumber == sequenceNumber) ||
                (!string.IsNullOrEmpty(x.PlateNumbers) && x.PlateNumbers == plateNumbers &&
                !string.IsNullOrEmpty(x.PlateLetters) && x.PlateLetters == plateLetters), cancellationToken);
        }

        public async Task<InquiryLog?> GetByCitizenAndVehicleIdAsync(Guid citizenId, Guid vehicleId, CancellationToken cancellationToken = default)
        {
            return await dbContext.InquiryLogs
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.CitizenId == citizenId && x.VehicleId == vehicleId, cancellationToken);
        }

        public void UpdateAsync(InquiryLog inquiryLog)
        {
            dbContext.InquiryLogs.Update(inquiryLog);
        }

        public async Task<int> SaveChangeAsync(CancellationToken cancellationToken = default)
        {
            return await dbContext.SaveChangesAsync(cancellationToken);
        }

    }
}
