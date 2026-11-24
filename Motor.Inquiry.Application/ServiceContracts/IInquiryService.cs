using Motor.Inquiry.Application.DTOs.Inquiry;

namespace Motor.Inquiry.Application.ServiceContracts
{
    public interface IInquiryService
    {
        Task<InquiryResponseDto> HandleInquiryAsync(InquiryRequestDto inquiryRequest, CancellationToken cancellationToken);
    }
}
