using FluentValidation;
using NexaPOS.Application.DTOs.Unit;

namespace NexaPOS.Application.Validators;

public class UpdateUnitValidator : AbstractValidator<UpdateUnitDto>
{
    public UpdateUnitValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("ناوی یەکە پێویستە.")
            .MaximumLength(50)
            .WithMessage("ناوی یەکە نابێت لە 50 پیت زیاتر بێت.");

        RuleFor(x => x.Symbol)
            .NotEmpty()
            .WithMessage("هێمای یەکە پێویستە.");
    }
}