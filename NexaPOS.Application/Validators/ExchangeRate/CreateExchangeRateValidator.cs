using FluentValidation;
using NexaPOS.Application.DTOs.ExchangeRate;

namespace NexaPOS.Application.Validators.ExchangeRate;

public class CreateExchangeRateValidator
    : AbstractValidator<CreateExchangeRateDto>
{
    public CreateExchangeRateValidator()
    {
        RuleFor(x => x.FromCurrencyId)
            .NotEmpty()
            .WithMessage("تکایە دراوی سەرچاوە هەڵبژێرە.");

        RuleFor(x => x.ToCurrencyId)
            .NotEmpty()
            .WithMessage("تکایە دراوی ئامانج هەڵبژێرە.");

        RuleFor(x => x)
            .Must(x => x.FromCurrencyId != x.ToCurrencyId)
            .WithMessage(
                "دراوی سەرچاوە و دراوی ئامانج نابێت هەمان دراو بن.");

        RuleFor(x => x.Rate)
            .GreaterThan(0)
            .WithMessage(
                "نرخی گۆڕینەوە دەبێت گەورەتر بێت لە سفر.");
    }

}