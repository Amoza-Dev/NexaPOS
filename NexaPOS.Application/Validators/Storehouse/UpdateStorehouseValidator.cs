using FluentValidation;
using NexaPOS.Application.DTOs.Storehouse;

namespace NexaPOS.Application.Validators.Storehouse;

public class UpdateStorehouseValidator : AbstractValidator<UpdateStorehouseDto>
{
    public UpdateStorehouseValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("ناوی کۆگا پێویستە.")
            .MaximumLength(200)
            .WithMessage("ناوی کۆگا دەبێت کەمتر لە ٢٠٠ پیت بێت.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("وەسف دەبێت کەمتر لە ١٠٠٠ پیت بێت.");

        RuleFor(x => x.ManagerName)
            .MaximumLength(200)
            .WithMessage("ناوی بەڕێوەبەر دەبێت کەمتر لە ٢٠٠ پیت بێت.");
    }
}