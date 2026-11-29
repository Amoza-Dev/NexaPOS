using FluentValidation;
using NexaPOS.Application.DTOs.FinancialTransaction;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Application.Validators;

public class FinancialTransactionValidator
    : AbstractValidator<CreateFinancialTransactionDto>
{
    public FinancialTransactionValidator()
    {
        RuleFor(x => x.AccountId)
            .NotEmpty()
            .WithMessage("حیساب پێویستە دیاری بکرێت.");

        RuleFor(x => x.CurrencyId)
            .NotEmpty()
            .WithMessage("دراو پێویستە دیاری بکرێت.");

        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage("بڕی پارە دەبێت لە سفر گەورەتر بێت.");

        RuleFor(x => x.ExchangeRate)
            .GreaterThan(0)
            .WithMessage("نرخی گۆڕین دەبێت لە سفر گەورەتر بێت.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrWhiteSpace(x.Description))
            .WithMessage("ڕوونکردنەوە زۆر درێژە.");

        RuleFor(x => x.ReferenceNumber)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.ReferenceNumber))
            .WithMessage("ژمارەی پسولە زۆر درێژە.");

        RuleFor(x => x.Date)
            .NotEmpty()
            .WithMessage("بەروار پێویستە دیاری بکرێت.");
    }
}