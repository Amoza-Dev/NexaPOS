using FluentValidation;
using NexaPOS.Application.DTOs.FinancialTransaction;

namespace NexaPOS.Application.Validators.FinancialTransaction;

public class UpdateFinancialTransactionValidator
    : AbstractValidator<UpdateFinancialTransactionDto>
{
    public UpdateFinancialTransactionValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("مامەڵە پێویستە دیاری بکرێت.");

        RuleFor(x => x.OriginalAmount)
            .GreaterThan(0)
            .WithMessage("بڕی پارە دەبێت لە سفر گەورەتر بێت.");

        RuleFor(x => x.ReferenceNumber)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.ReferenceNumber))
            .WithMessage("ژمارەی پسولە زۆر درێژە.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrWhiteSpace(x.Description))
            .WithMessage("ڕوونکردنەوە زۆر درێژە.");

        RuleFor(x => x.Date)
            .NotEmpty()
            .WithMessage("بەروار پێویستە دیاری بکرێت.");
    }
}