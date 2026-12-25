using FluentValidation;
using NexaPOS.Application.DTOs.ExpenseType;

namespace NexaPOS.Application.Validators.ExpenseType;

public class UpdateExpenseTypeValidator : AbstractValidator<UpdateExpenseTypeDto>
{
    public UpdateExpenseTypeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("ناسنامەی جۆری خەرجی دروست نییە");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("ناوی جۆری خەرجی پێویستە")
            .MaximumLength(100)
            .WithMessage("ناوی جۆری خەرجی نابێت لە ١٠٠ پیت زیاتر بێت");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("تێبینی نابێت لە ٥٠٠ پیت زیاتر بێت");
    }
}