
using FluentValidation;
using NexaPOS.Application.DTOs.Shifts;

public class CreateShiftDtoValidator : AbstractValidator<CreateShiftDto>
{
    public CreateShiftDtoValidator()
    {
        RuleFor(s => s.Name)
            .NotEmpty().WithMessage("ناوی شەفت پێویستە.")
            .MaximumLength(200).WithMessage("ناوی شەفت نابێت لە 200 پیت زیاتر بێت.");

        RuleFor(s => s.ManagerName)
            .MaximumLength(200).WithMessage("ناوی بەرێوەبەر نابێت لە 200 پیت زیاتر بێت.");

        RuleFor(s => s.BranchId)
            .NotEmpty().WithMessage("لق پێویستە.");
    }
}
