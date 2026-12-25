using FluentValidation;
using NexaPOS.Application.DTOs.Unit;

namespace NexaPOS.Application.Validators;

public class CreateUnitValidator : AbstractValidator<CreateUnitDto>
{
    public CreateUnitValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("ناوی یەکە پێویستە.")
            .MaximumLength(50)
            .WithMessage("ناوی یەکە نابێت لە 50 پیت زیاتر بێت.");

        RuleFor(x => x.Symbol)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("هێمای یەکە پێویستە.");
    }
}