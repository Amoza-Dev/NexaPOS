using FluentValidation;
using NexaPOS.Application.DTOs.Unit;
using NexaPOS.Application.Interfaces;

public class UnitValidator : AbstractValidator<UnitDto>
{
    private readonly IUnitService _unitService;

    public UnitValidator(IUnitService unitService)
    {
        _unitService = unitService;

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("ناوی یەکە پێویستە و نابێت بەتاڵ بێت.")
            .MaximumLength(50).WithMessage("ناوی یەکە دەبێت کەمتر بێت لە 50 پیت.")
            .MustAsync(async (name, cancellation) =>
            {
                var exists = await _unitService.ExistsByNameAsync(name);
                return !exists;
            })
            .WithMessage("ئەم ناوی یەکەیە پێشتر تۆمارکراوە.");
    }
}