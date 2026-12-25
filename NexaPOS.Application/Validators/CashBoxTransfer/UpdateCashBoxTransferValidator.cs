
using FluentValidation;
using NexaPOS.Application.DTOs.CashBoxTransfer;

namespace NexaPOS.Application.Validators.CashBoxTransfer;

public class UpdateCashBoxTransferValidator
    : AbstractValidator<UpdateCashBoxTransferDto>
{
    public UpdateCashBoxTransferValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("ناسنامەی گواستنەوە پێویستە.");

        RuleFor(x => x.FromAmount)
            .GreaterThan(0)
            .WithMessage("بڕی پارەی سەرچاوە دەبێت لە سفر گەورەتر بێت.");

        RuleFor(x => x.TransferDate)
            .NotEmpty()
            .WithMessage("بەرواری گواستنەوە پێویستە.");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("وەسف نابێت لە 500 پیت زیاتر بێت.");

        RuleFor(x => x.Note)
            .MaximumLength(1000)
            .WithMessage("تێبینی نابێت لە 1000 پیت زیاتر بێت.");
    }
}
