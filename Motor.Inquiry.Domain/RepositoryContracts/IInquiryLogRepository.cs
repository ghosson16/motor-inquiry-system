using Motor.Inquiry.Domain.Entities;

namespace Motor.Inquiry.Domain.RepositoryContracts
{
    public interface IInquiryLogRepository : IBaseRepository<InquiryLog>
    {
        Task<InquiryLog?> GetRecentInquiryAsync(string nationalId, string? sequenceNumber, string? plateNumbers, string? plateLetters, CancellationToken cancellationToken = default);
        Task<InquiryLog?> GetByCitizenAndVehicleIdAsync(Guid citizenId, Guid vehicleId, CancellationToken cancellationToken = default);
        Task<int> SaveChangeAsync(CancellationToken cancellationToken = default);
    }
}
