using FluentValidation;
using Microsoft.Extensions.Localization;
using Yaqeen.Application.Resources;

namespace Yaqeen.Application.DTOs.Citizen.Validotors
{
    public class AddressRequestDtoValidator : AbstractValidator<AddressRequestDto>
    {
        public AddressRequestDtoValidator(IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(c => c.NationalId)
               .NotEmpty().WithMessage(localizer["NationalIdRequired"].Value)
               .Length(10).WithMessage(localizer["NationalIdLength"].Value)
               .Matches(@"^[0-9]+$").WithMessage(localizer["NationalIdNumeric"].Value);
        }
    }
}
