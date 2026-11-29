using FluentValidation;
using NexaPOS.Application.DTOs.CashBoxOutIn;
using NexaPOS.Domain.Enums;

namespace NexaPOS.Application.Validators.CashBoxOutIn
{
    public class UpdateCashBoxOutInValidator
        : AbstractValidator<UpdateCashBoxOutInDto>
    {
        public UpdateCashBoxOutInValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("ناسنامەی مامەڵە نادروستە.");

            RuleFor(x => x.CashBoxId)
                .NotEmpty()
                .WithMessage("تکایە خەزێنە هەڵبژێرە.");

            RuleFor(x => x.Type)
                .Must(x =>
                    x == CashBoxTransactionType.CashIn ||
                    x == CashBoxTransactionType.CashOut)
                .WithMessage("جۆری مامەڵە نادروستە.");

            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .WithMessage("بڕی پارە دەبێت لە سفر گەورەتر بێت.");

            RuleFor(x => x.TransactionDate)
                .NotEmpty()
                .WithMessage("تکایە بەرواری مامەڵە دیاری بکە.");

            RuleFor(x => x.Note)
                .MaximumLength(500)
                .WithMessage("تێبینی نابێت لە 500 پیت زیاتر بێت.");
        }
    }
}