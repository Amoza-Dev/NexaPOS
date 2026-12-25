
using FluentValidation;
using NexaPOS.Application.DTOs.Product;

namespace NexaPOS.Application.Validators.Products;

public class UpdateProductValidator : AbstractValidator<UpdateProductDto>
{
    public UpdateProductValidator()
    {
        RuleFor(p => p.Name)
            .NotEmpty()
            .WithMessage("ناوی بەرهەم پێویستە.")
            .MaximumLength(200)
            .WithMessage("ناوی بەرهەم نابێت لە 200 پیت زیاتر بێت.");

        RuleFor(p => p.CategoryId)
            .NotEmpty()
            .WithMessage("پێویستە پۆلێن هەڵبژێریت.");

        RuleFor(p => p.MinimumStock)
            .GreaterThanOrEqualTo(0)
            .WithMessage("کەمترین بڕی کۆگا نابێت سالب بێت.");

        RuleFor(p => p.SKU)
            .MaximumLength(100)
            .When(p => !string.IsNullOrWhiteSpace(p.SKU))
            .WithMessage("SKU نابێت لە 100 پیت زیاتر بێت.");

        RuleFor(p => p)
            .Must(HaveSkuOrBarcode)
            .WithMessage("دەبێت SKU یان لانیکەم یەک بارکۆد هەبێت.");

        RuleFor(p => p.Units)
            .NotEmpty()
            .WithMessage("لانیکەم یەک یەکەی پێوانە پێویستە.");

        RuleFor(p => p.Units)
            .Must(HaveExactlyOneBaseUnit)
            .WithMessage("دەبێت تەنها یەک یەکەی بنەڕەتی هەبێت.");

        RuleForEach(p => p.Units)
            .ChildRules(unit =>
            {
                unit.RuleFor(u => u.UnitId)
                    .NotEmpty()
                    .WithMessage("یەکەی پێوانە پێویستە.");

                unit.RuleFor(u => u.ConversionFactor)
                    .GreaterThan(0)
                    .WithMessage("فاکتەری گۆڕین دەبێت لە سفر زیاتر بێت.");

                unit.RuleFor(u => u.CostPrice)
                    .GreaterThanOrEqualTo(0)
                    .WithMessage("نرخی کڕین نابێت سالب بێت.");

                unit.RuleFor(u => u.SellingPrice)
                    .GreaterThanOrEqualTo(0)
                    .WithMessage("نرخی فرۆشتن نابێت سالب بێت.");
            });

        RuleForEach(p => p.Barcodes)
            .ChildRules(barcode =>
            {
                barcode.RuleFor(b => b.Name)
                    .NotEmpty()
                    .WithMessage("ناوی جۆری بەرهەم پێویستە.")
                    .When(b => !string.IsNullOrWhiteSpace(b.Barcode));

                barcode.RuleFor(b => b.Name)
                    .MaximumLength(200)
                    .When(b => !string.IsNullOrWhiteSpace(b.Name));

                barcode.RuleFor(b => b.Barcode)
                    .MaximumLength(100)
                    .When(b => !string.IsNullOrWhiteSpace(b.Barcode));
            });

        RuleFor(p => p.Barcodes)
            .Must(HaveUniqueBarcodes)
            .WithMessage("بارکۆدەکان نابێت دووبارە بن.");
    }

    private static bool HaveSkuOrBarcode(UpdateProductDto product)
    {
        return !string.IsNullOrWhiteSpace(product.SKU) ||
               (product.Barcodes?.Any(b =>
                   !string.IsNullOrWhiteSpace(b.Barcode)) ?? false);
    }

    private static bool HaveExactlyOneBaseUnit(List<ProductUnitDto> units)
    {
        return units is not null &&
               units.Count(u => u.IsBaseUnit) == 1;
    }

    private static bool HaveUniqueBarcodes(List<ProductBarcodeDto> barcodes)
    {
        if (barcodes is null)
            return true;

        var values = barcodes
            .Where(b => !string.IsNullOrWhiteSpace(b.Barcode))
            .Select(b => b.Barcode.Trim());

        return values.Distinct(StringComparer.OrdinalIgnoreCase).Count()
               == values.Count();
    }
}
