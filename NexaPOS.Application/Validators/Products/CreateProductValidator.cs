using FluentValidation;
using NexaPOS.Application.DTOs.Product;

namespace NexaPOS.Application.Validators.Products;

public class CreateProductValidator
    : AbstractValidator<CreateProductDto>
{
    public CreateProductValidator()
    {
        // =========================
        // PRODUCT
        // =========================

        RuleFor(p => p.Name)
            .NotEmpty()
            .WithMessage(
                "ناوی بەرهەم پێویستە.")
            .MaximumLength(200)
            .WithMessage(
                "ناوی بەرهەم نابێت لە 200 پیت زیاتر بێت.");

        RuleFor(p => p.CategoryId)
            .NotEmpty()
            .WithMessage(
                "پێویستە پۆلێن (Category) هەڵبژێریت.");

        RuleFor(p => p.MinimumStock)
            .GreaterThanOrEqualTo(0)
            .WithMessage(
                "کەمترین بڕی کۆگا نابێت سالب بێت.");

        // =========================
        // SKU
        // =========================

        RuleFor(p => p.SKU)
            .MaximumLength(100)
            .WithMessage(
                "کۆدی دەستی (SKU) نابێت لە 100 پیت زیاتر بێت.")
            .When(p =>
                !string.IsNullOrWhiteSpace(p.SKU));

        // =========================
        // SKU OR BARCODE
        // =========================

        RuleFor(p => p)
            .Must(HaveSkuOrBarcode)
            .WithMessage(
                "دەبێت کۆدی دەستی (SKU) یان لانیکەم یەک بارکۆد هەبێت.");

        // =========================
        // PRODUCT UNITS
        // =========================

        RuleFor(p => p.Units)
            .NotEmpty()
            .WithMessage(
                "پێویستە بە لایەنی کەمەوە یەک یەکەی پێوانە (Unit) هەبێت.");

        RuleFor(p => p.Units)
            .Must(HaveExactlyOneBaseUnit)
            .WithMessage(
                "پێویستە تەنها یەک یەکەی سەرەکی (Base Unit) دیاری بکرێت.");

        RuleForEach(p => p.Units)
            .ChildRules(unit =>
            {
                unit.RuleFor(u => u.UnitId)
                    .NotEmpty()
                    .WithMessage(
                        "یەکەی پێوانە پێویستە.");

                unit.RuleFor(u => u.ConversionFactor)
                    .GreaterThan(0)
                    .WithMessage(
                        "رێژەی گۆڕین (Conversion Factor) دەبێت گەورەتر بێت لە سفر.");

                unit.RuleFor(u => u.CostPrice)
                    .GreaterThanOrEqualTo(0)
                    .WithMessage(
                        "نرخی کڕین نابێت سالب بێت.");

                unit.RuleFor(u => u.SellingPrice)
                    .GreaterThanOrEqualTo(0)
                    .WithMessage(
                        "نرخی فرۆشتن نابێت سالب بێت.");
            });

        // =========================
        // PRODUCT BARCODES
        // =========================

        RuleForEach(p => p.Barcodes)
            .ChildRules(barcode =>
            {
                // Barcode optional ـە.
                // بەڵام ئەگەر Barcode هەبێت،
                // Name ـی جۆریش پێویستە.

                barcode.RuleFor(b => b.Name)
                    .NotEmpty()
                    .WithMessage(
                        "ناوی جۆری بەرهەم پێویستە.")
                    .When(b =>
                        !string.IsNullOrWhiteSpace(b.Barcode));

                barcode.RuleFor(b => b.Name)
                    .MaximumLength(200)
                    .WithMessage(
                        "ناوی جۆری بەرهەم نابێت لە 200 پیت زیاتر بێت.")
                    .When(b =>
                        !string.IsNullOrWhiteSpace(b.Name));

                barcode.RuleFor(b => b.Barcode)
                    .MaximumLength(100)
                    .WithMessage(
                        "بارکۆد نابێت لە 100 پیت زیاتر بێت.")
                    .When(b =>
                        !string.IsNullOrWhiteSpace(b.Barcode));
            });

        // =========================
        // UNIQUE BARCODES
        // =========================

        RuleFor(p => p.Barcodes)
            .Must(HaveUniqueBarcodes)
            .WithMessage(
                "بارکۆدەکان نابێت دووبارە بن.");
    }

    // =========================
    // SKU OR BARCODE
    // =========================

    private bool HaveSkuOrBarcode(
        CreateProductDto product)
    {
        var hasSku =
            !string.IsNullOrWhiteSpace(product.SKU);

        var hasBarcode =
            product.Barcodes != null &&
            product.Barcodes.Any(
                b =>
                    !string.IsNullOrWhiteSpace(b.Barcode));

        return hasSku || hasBarcode;
    }

    // =========================
    // BASE UNIT
    // =========================

    private bool HaveExactlyOneBaseUnit(
        List<ProductUnitDto> units)
    {
        return units != null &&
               units.Count(u => u.IsBaseUnit) == 1;
    }

    // =========================
    // UNIQUE BARCODES
    // =========================

    private bool HaveUniqueBarcodes(
        List<ProductBarcodeDto> barcodes)
    {
        if (barcodes == null)
        {
            return true;
        }

        var validBarcodes = barcodes
            .Where(x =>
                !string.IsNullOrWhiteSpace(x.Barcode))
            .Select(x =>
                x.Barcode.Trim())
            .ToList();

        return validBarcodes
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count()
            == validBarcodes.Count;
    }
}