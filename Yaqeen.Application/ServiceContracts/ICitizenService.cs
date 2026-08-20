using Yaqeen.Application.DTOs.Citizen;

namespace Yaqeen.Application.ServiceContracts
{
    public interface ICitizenService
    {
        Task<CitizenResponseDto> ValidateCitizenAsync(CitizenRequestDto CitizenRequest, CancellationToken cancellationToken);
    }
}
