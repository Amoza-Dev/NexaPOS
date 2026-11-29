using FluentValidation;
using NexaPOS.Application.DTOs.ExchangeRate;

namespace NexaPOS.Application.Validators.ExchangeRate;

public class UpdateExchangeRateValidator
    : AbstractValidator<UpdateExchangeRateDto>
{
    public UpdateExchangeRateValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(
                "ناسنامەی نرخی گۆڕینەوە دروست نییە.");

        RuleFor(x => x.Rate)
            .GreaterThan(0)
            .WithMessage(
                "نرخی گۆڕینەوە دەبێت گەورەتر بێت لە سفر.");
    }
}