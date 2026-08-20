using FluentValidation;

namespace Yaqeen.Application.DTOs.Vehicle.Validotors
{
    public class SequenceNumberRequestDtoValidator : AbstractValidator<SequenceNumberRequestDto>
    {
        public SequenceNumberRequestDtoValidator()
        {
            RuleFor(v => v.SequenceNumber)
                .NotEmpty().WithMessage("Plate Numbers is required.");
        }
    }
}
