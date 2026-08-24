using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Localization;
using Yaqeen.Application.DTOs.Citizen;
using Yaqeen.Application.Exceptions;
using Yaqeen.Application.Resources;
using Yaqeen.Application.ServiceContracts;
using Yaqeen.Domain.RepositoryContracts;


namespace Yaqeen.Application.Services
{
    public class CitizenService(IMapper mapper, ICitizenRepository citizenRepository,
        IValidator<CitizenRequestDto> citizenValidator, IValidator<AddressRequestDto> addressValidator,
        IStringLocalizer<SharedResources> localizer) : ICitizenService
    {
        public async Task<CitizenResponseDto> ValidateCitizenAsync(CitizenRequestDto citizenRequest, CancellationToken cancellationToken)
        {
            var validationResult = await citizenValidator.ValidateAsync(citizenRequest, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
            }

            var citizen = await citizenRepository.GetByNationalIdAndBirthDateAsync(citizenRequest.NationalId, citizenRequest.DateOfBirth, cancellationToken)
                ?? throw new BadRequestException(localizer["InvalidCitizen"].Value);

            var citizenResponse = mapper.Map<CitizenResponseDto>(citizen)
                ?? throw new BadRequestException(localizer["FailedToProcessRequest"].Value);

            return citizenResponse;
        }

        public async Task<List<AddressResponseDto>> GetCitizenAddressesAsync(AddressRequestDto addressRequest, CancellationToken cancellationToken)
        {
            var validationResult = await addressValidator.ValidateAsync(addressRequest, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
            }

            var addresses = await citizenRepository.GetAddressesByNationalIdAsync(addressRequest.NationalId, cancellationToken);

            if (addresses == null || addresses.Count == 0)
            {
                throw new NotFoundException(localizer["AddressNotFound"].Value);
            }

            var addressResponses = mapper.Map<List<AddressResponseDto>>(addresses);
            return addressResponses;

        }
    }
}
