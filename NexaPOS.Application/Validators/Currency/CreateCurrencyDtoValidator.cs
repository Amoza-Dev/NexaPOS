using FluentValidation;
using NexaPOS.Application.DTOs.Currency;

public class CreateCurrencyDtoValidator : AbstractValidator<CreateCurrencyDto>
{
    public CreateCurrencyDtoValidator()
    {
        RuleFor(c => c.Code)
            .NotEmpty().WithMessage("کۆدی دراو پێویستە.")
            .MaximumLength(10).WithMessage("کۆدی دراو نابێت لە 10 پیت زیاتر بێت.");

        RuleFor(c => c.Name)
            .NotEmpty().WithMessage("ناوی دراو پێویستە.")
            .MaximumLength(100).WithMessage("ناوی دراو نابێت لە 100 پیت زیاتر بێت.");

        RuleFor(c => c.Symbol)
            .NotEmpty().WithMessage("هێمای دراو پێویستە.")
            .MaximumLength(10).WithMessage("هێمای دراو نابێت لە 10 پیت زیاتر بێت.");

        RuleFor(c => c.DecimalPlaces)
            .GreaterThanOrEqualTo(0).WithMessage("ژمارەی خانە دەیییەکان نابێت سالب بێت.");
    }
}