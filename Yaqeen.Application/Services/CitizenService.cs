using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Localization;
using Yaqeen.Application.DTOs.Citizen;
using Yaqeen.Application.Exceptions;
using Yaqeen.Application.Resources;
using Yaqeen.Application.ServiceContracts;
using Yaqeen.Domain.Entities;
using Yaqeen.Domain.RepositoryContracts;


namespace Yaqeen.Application.Services
{
    public class CitizenService(IMapper mapper, ICitizenRepository citizenRepository, IValidator<CitizenRequestDto> validator, IStringLocalizer<SharedResources> localizer) : ICitizenService
    {

        public async Task<CitizenResponseDto> ValidateCitizenAsync(CitizenRequestDto citizenRequest, CancellationToken cancellationToken)
        {
            var validationResult = await validator.ValidateAsync(citizenRequest, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
            }

            var citizen = await citizenRepository.GetByNationalIdAndBirthDateAsync(mapper.Map<Citizen>(citizenRequest), cancellationToken) 
                ?? throw new BadRequestException(localizer["InvalidCitizen"].Value);

            var citizenResponse = mapper.Map<CitizenResponseDto>(citizen) 
                ?? throw new BadRequestException(localizer["FailedToProcessRequest"].Value);

            return citizenResponse;
        }
    }
}
