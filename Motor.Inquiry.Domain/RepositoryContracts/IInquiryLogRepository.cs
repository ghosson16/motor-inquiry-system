using Motor.Inquiry.Domain.Entities;

namespace Motor.Inquiry.Domain.RepositoryContracts
{
    public interface IInquiryLogRepository 
    {
        Task<InquiryLog?> GetRecentInquiryAsync(string nationalId, string? sequenceNumber, string? plateNumbers, string? plateLetters, CancellationToken cancellationToken = default);
        Task<InquiryLog?> GetByCitizenAndVehicleIdAsync(Guid citizenId, Guid vehicleId, CancellationToken cancellationToken = default);
        Task AddAsync(InquiryLog inquiryLog, CancellationToken cancellationToken = default);
        void UpdateAsync(InquiryLog inquiryLog);
        Task<int> SaveChangeAsync(CancellationToken cancellationToken = default);
    }
}
