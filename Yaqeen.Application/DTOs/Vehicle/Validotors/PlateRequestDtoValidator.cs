using FluentValidation;
using Microsoft.Extensions.Localization;
using Yaqeen.Application.Resources;

namespace Yaqeen.Application.DTOs.Vehicle.Validotors
{
    public class PlateRequestDtoValidator : AbstractValidator<PlateRequestDto>
    {
        public PlateRequestDtoValidator(IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(v => v.PlateNumbers)
                .NotEmpty().WithMessage(localizer["PlateNumbersRequired"].Value);

            RuleFor(v => v.PlateLetters)
                .NotEmpty().WithMessage(localizer["PlateLettersRequired"].Value)
                .Length(3).WithMessage(localizer["PlateLettersLength"].Value);
        }
    }
}
