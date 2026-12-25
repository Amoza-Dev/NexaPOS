
using FluentValidation;
using NexaPOS.Application.DTOs.ExchangeRate;

namespace NexaPOS.Application.Validators.ExchangeRate;

public class CreateExchangeRateValidator
    : AbstractValidator<CreateExchangeRateDto>
{
    public CreateExchangeRateValidator()
    {
        RuleFor(x => x.CurrencyId)
            .NotEmpty()
            .WithMessage("تکایە دراو هەڵبژێرە.");

        RuleFor(x => x.Rate)
            .GreaterThan(0)
            .WithMessage(
                "نرخی گۆڕینەوە دەبێت گەورەتر بێت لە سفر.");
    }
}
