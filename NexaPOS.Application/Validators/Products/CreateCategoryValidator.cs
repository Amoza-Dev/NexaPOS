using FluentValidation;
using NexaPOS.Application.DTOs.Category;

namespace NexaPOS.Application.Validators;

public class CreateCategoryValidator : AbstractValidator<CreateCategoryDto>
{
    public CreateCategoryValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("ناوی پۆلێن پێویستە.")
            .MaximumLength(100)
            .WithMessage("ناوی پۆلێن نابێت لە 100 پیت زیاتر بێت.");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("وەسفی پۆلێن نابێت لە 500 پیت زیاتر بێت.");
    }
}