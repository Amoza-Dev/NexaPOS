using FluentValidation;
using NexaPOS.Application.DTOs.Account;

namespace NexaPOS.Application.Validators.Account;

public class CreateAccountValidator : AbstractValidator<CreateAccountDto>
{
    public CreateAccountValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("ناوی حیساب پێویستە.")
            .MaximumLength(200)
            .WithMessage("ناوی حیساب نابێت لە ٢٠٠ پیت زیاتر بێت.");

        RuleFor(x => x.Phone)
            .MaximumLength(50)
            .WithMessage("ژمارەی تەلەفۆن زۆر درێژە.");

        RuleFor(x => x.Address)
            .MaximumLength(500)
            .WithMessage("ناونیشان زۆر درێژە.");

        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .WithMessage("تێبینی زۆر درێژە.");

        RuleFor(x => x)
            .Must(x => x.IsCustomer || x.IsSupplier || x.IsOther || x.IsExpense)
            .WithMessage("دەبێت لانیکەم یەک جۆری حیساب دیاری بکرێت.");

        RuleFor(x => x.OpeningBalance)
            .GreaterThanOrEqualTo(0)
            .WithMessage("بڕی کردنەوەی حیساب نابێت کەمتر لە سفر بێت.");

        RuleFor(x => x.OpeningBalanceCurrencyId)
            .NotEmpty()
            .When(x => x.OpeningBalance > 0)
            .WithMessage("دراوی بڕی سەرەتایی پێویستە دیاری بکرێت.");

        RuleFor(x => x.OpeningBalanceExchangeRate)
            .GreaterThan(0)
            .When(x => x.OpeningBalance > 0)
            .WithMessage("نرخی گۆڕینی بڕی سەرەتایی دەبێت لە سفر گەورەتر بێت.");
    }
}

