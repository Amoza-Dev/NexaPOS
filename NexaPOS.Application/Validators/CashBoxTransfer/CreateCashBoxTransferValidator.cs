
using FluentValidation;
using NexaPOS.Application.DTOs.CashBoxTransfer;

namespace NexaPOS.Application.Validators.CashBoxTransfer
{
    public class CreateCashBoxTransferValidator
        : AbstractValidator<CreateCashBoxTransferDto>
    {
        public CreateCashBoxTransferValidator()
        {
            RuleFor(x => x.FromCashBoxId)
                .NotEmpty()
                .WithMessage("تکایە خەزێنەی سەرچاوە هەڵبژێرە.");

            RuleFor(x => x.ToCashBoxId)
                .NotEmpty()
                .WithMessage("تکایە خەزێنەی مەبەست هەڵبژێرە.")
                .NotEqual(x => x.FromCashBoxId)
                .WithMessage("خەزێنەی سەرچاوە و مەبەست نابێت یەکسان بن.");

            RuleFor(x => x.FromAmount)
                .GreaterThan(0)
                .WithMessage("بڕی پارەی سەرچاوە دەبێت لە سفر گەورەتر بێت.");

            RuleFor(x => x.TransferDate)
                .NotEmpty()
                .WithMessage("تکایە بەرواری گواستنەوە دیاری بکە.");

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .WithMessage("وەسف نابێت لە 500 پیت زیاتر بێت.");

            RuleFor(x => x.Note)
                .MaximumLength(1000)
                .WithMessage("تێبینی نابێت لە 1000 پیت زیاتر بێت.");
        }
    }
}
