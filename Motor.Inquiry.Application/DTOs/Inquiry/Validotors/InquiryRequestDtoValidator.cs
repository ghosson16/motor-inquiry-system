using FluentValidation;
using Microsoft.Extensions.Localization;
using Motor.Inquiry.Application.Resources;

namespace Motor.Inquiry.Application.DTOs.Inquiry.Validotors
{
    public class InquiryRequestDtoValidator : AbstractValidator<InquiryRequestDto>
    {
        public InquiryRequestDtoValidator(IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(c => c.NationalId)
                .NotEmpty().WithMessage(localizer["NationalIdRequired"].Value)
                .Length(10).WithMessage(localizer["NationalIdLength"].Value)
                .Matches(@"^[0-9]+$").WithMessage(localizer["NationalIdNumeric"].Value);

            RuleFor(c => c.DateOfBirth)
                .NotEmpty().WithMessage(localizer["DateOfBirthRequired"].Value)
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today)).WithMessage(localizer["DateOfBirthFuture"].Value);

            RuleFor(v => v).Custom((request, context) =>
            {
                bool hasSequenceNumber = !string.IsNullOrEmpty(request.SequenceNumber);
                bool hasPlateNumber = !string.IsNullOrEmpty(request.PlateNumbers);
                if (!(hasSequenceNumber ^ hasPlateNumber))
                {
                    context.AddFailure(localizer["InquiryTypeExclusive"].Value);
                }
                else if (hasPlateNumber)
                {
                    if (request.PlateLetters == null)
                    {
                        context.AddFailure(localizer["PlateLettersRequired"].Value);

                    }
                    else if (request.PlateLetters.Length != 3)
                    {
                        context.AddFailure(localizer["PlateLettersLength"].Value);
                    }
                }
            });
        }
    }
}
