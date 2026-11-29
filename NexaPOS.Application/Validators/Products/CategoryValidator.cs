using FluentValidation;
using NexaPOS.Application.DTOs.Category;
using NexaPOS.Application.Interfaces;

public class CategoryValidator : AbstractValidator<CategoryDto>
{
    private readonly ICategoryService _categoryService;

    public CategoryValidator(ICategoryService categoryService)
    {
        _categoryService = categoryService;

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("ناوی پۆلێن پێویستە و نابێت بەتاڵ بێت.")
            .MaximumLength(100).WithMessage("ناوی پۆلێن دەبێت کەمتر بێت لە 100 پیت.")
            .MustAsync(async (name, cancellation) =>
            {
                var exists = await _categoryService.ExistsByNameAsync(name);
                return !exists; 
            })
            .WithMessage("ئەم ناوی پۆلێنە پێشتر تۆمارکراوە، تکایە ناوی جیاواز بەکاربهێنە.");
    }
}