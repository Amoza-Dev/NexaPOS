using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.Product;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities;
using NexaPOS.Infrastructure.Persistence;

namespace NexaPOS.Infrastructure.Services;

public class ProductService : IProductService
{
    private const int MaxPageSize = 100;

    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public ProductService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    // =========================================================
    // SHARED DTO PROJECTION
    // =========================================================

    private static readonly Expression<Func<Product, ProductDto>> ToDto =
        p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            SKU = p.SKU,
            Description = p.Description,
            MainImagePath = p.MainImagePath,
            CategoryId = p.CategoryId,
            MinimumStock = p.MinimumStock,
            IsActive = p.IsActive,

            Units =
                p.ProductUnits
                    .Where(u => !u.IsDeleted)
                    .Select(u => new ProductUnitDto
                    {
                        Id = u.Id,
                        UnitId = u.UnitId,
                        ConversionFactor = u.ConversionFactor,
                        IsBaseUnit = u.IsBaseUnit,
                        CostPrice = u.CostPrice,
                        SellingPrice = u.SellingPrice
                    })
                    .ToList(),

            Barcodes =
                p.ProductBarcodes
                    .Where(b => !b.IsDeleted)
                    .Select(b => new ProductBarcodeDto
                    {
                        Id = b.Id,
                        Name = b.Name,
                        Barcode = b.Barcode
                    })
                    .ToList()
        };

    // =========================================================
    // CREATE PRODUCT
    // =========================================================

    public async Task<Guid> CreateProductAsync(
        CreateProductDto request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var name = NormalizeText(request.Name);

        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException(
                "ناوی بەرهەم پێویستە.");

        if (request.MinimumStock < 0)
            throw new InvalidOperationException(
                "کەمترین بڕی کۆگا ناتوانێت کەمتر لە صفر بێت.");

        // NORMALIZE

        var sku = NormalizeSku(request.SKU);
        var barcodes = NormalizeBarcodes(request.Barcodes);

        // VALIDATION (بێ داتابەیس)

        ValidateSkuOrBarcode(sku, barcodes);
        ValidateDuplicateBarcodes(barcodes);
        ValidateUnits(request.Units);

        // VALIDATION (بە داتابەیس)

        var categoryId =
            await ValidateCategoryAsync(
                context, request.CategoryId, cancellationToken);

        await ValidateUnitsExistAsync(
            context, request.Units, cancellationToken);

        await ValidateCodesAvailableAsync(
            context, sku, barcodes, null, cancellationToken);

        // CREATE PRODUCT

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = name,
            SKU = sku,
            Description = NormalizeNullableText(request.Description),
            CategoryId = categoryId,
            MinimumStock = request.MinimumStock,
            IsActive = true,
            IsDeleted = false
        };

        foreach (var unitDto in request.Units)
        {
            product.ProductUnits.Add(
                new ProductUnit
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    UnitId = unitDto.UnitId!.Value,
                    ConversionFactor = unitDto.ConversionFactor,
                    IsBaseUnit = unitDto.IsBaseUnit,
                    CostPrice = unitDto.CostPrice,
                    SellingPrice = unitDto.SellingPrice,
                    IsDeleted = false
                });
        }

        foreach (var barcodeDto in barcodes)
        {
            product.ProductBarcodes.Add(
                new ProductBarcode
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    Name = barcodeDto.Name,
                    Barcode = barcodeDto.Barcode,
                    IsDeleted = false
                });
        }

        context.Products.Add(product);

        await SaveAsync(context, cancellationToken);

        return product.Id;
    }

    // =========================================================
    // UPDATE PRODUCT
    // =========================================================

    public async Task UpdateProductAsync(
        Guid id,
        UpdateProductDto request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var product =
            await context.Products
                .Include(p => p.ProductUnits)
                .Include(p => p.ProductBarcodes)
                .FirstOrDefaultAsync(
                    p => p.Id == id && !p.IsDeleted,
                    cancellationToken);

        if (product is null)
            throw new InvalidOperationException(
                "بەرهەم نەدۆزرایەوە.");

        var name = NormalizeText(request.Name);

        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException(
                "ناوی بەرهەم پێویستە.");

        if (request.MinimumStock < 0)
            throw new InvalidOperationException(
                "کەمترین بڕی کۆگا ناتوانێت کەمتر لە صفر بێت.");

        // NORMALIZE

        var sku = NormalizeSku(request.SKU);
        var barcodes = NormalizeBarcodes(request.Barcodes);

        // VALIDATION (بێ داتابەیس)

        ValidateSkuOrBarcode(sku, barcodes);
        ValidateDuplicateBarcodes(barcodes);
        ValidateUnits(request.Units);

        // VALIDATION (بە داتابەیس)

        var categoryId =
            await ValidateCategoryAsync(
                context, request.CategoryId, cancellationToken);

        await ValidateUnitsExistAsync(
            context, request.Units, cancellationToken);

        await ValidateCodesAvailableAsync(
            context, sku, barcodes, id, cancellationToken);

        // UPDATE BASIC INFORMATION

        product.Name = name;
        product.SKU = sku;
        product.Description = NormalizeNullableText(request.Description);
        product.CategoryId = categoryId;
        product.MinimumStock = request.MinimumStock;
        product.IsActive = request.IsActive;

        // SYNCHRONIZE

        SynchronizeUnits(context, product, request.Units);
        SynchronizeBarcodes(context, product, barcodes);

        await SaveAsync(context, cancellationToken);
    }

    // =========================================================
    // SYNCHRONIZE UNITS
    // =========================================================

    private static void SynchronizeUnits(
        ApplicationDbContext context,
        Product product,
        List<ProductUnitDto> requestedUnits)
    {
        var now = DateTime.UtcNow;

        // ئەو Id یانەی کلاینت ناردوونی و لە ئەم بەرهەمەدا هەن
        // (بۆ ئەوەی fallback ی UnitId هەمان ڕیز دووبارە نەبەستێتەوە)
        var reservedIds =
            requestedUnits
                .Where(u => u.Id.HasValue)
                .Select(u => u.Id!.Value)
                .ToHashSet();

        var kept = new HashSet<Guid>();

        foreach (var unitDto in requestedUnits)
        {
            var unitId = unitDto.UnitId!.Value;

            ProductUnit? existing = null;

            // 1) بەپێی Id
            if (unitDto.Id.HasValue)
            {
                existing =
                    product.ProductUnits.FirstOrDefault(
                        u => u.Id == unitDto.Id.Value);
            }

            // 2) بەپێی UnitId (چالاک یان سڕاوە)
            existing ??=
                product.ProductUnits.FirstOrDefault(
                    u =>
                        u.UnitId == unitId &&
                        !reservedIds.Contains(u.Id) &&
                        !kept.Contains(u.Id));

            if (existing is not null)
            {
                existing.UnitId = unitId;
                existing.ConversionFactor = unitDto.ConversionFactor;
                existing.IsBaseUnit = unitDto.IsBaseUnit;
                existing.CostPrice = unitDto.CostPrice;
                existing.SellingPrice = unitDto.SellingPrice;
                existing.IsDeleted = false;
                existing.DeletedAt = null;

                kept.Add(existing.Id);
                continue;
            }

            // 3) نوێ
            var newUnit = new ProductUnit
            {
                Id = Guid.NewGuid(),
                ProductId = product.Id,
                UnitId = unitId,
                ConversionFactor = unitDto.ConversionFactor,
                IsBaseUnit = unitDto.IsBaseUnit,
                CostPrice = unitDto.CostPrice,
                SellingPrice = unitDto.SellingPrice,
                IsDeleted = false
            };

            // بە ڕوونی Added — بۆ ئەوەی EF وەک Modified نەیبینێت
            context.Entry(newUnit).State = EntityState.Added;

            kept.Add(newUnit.Id);
        }

        // Soft delete ی ئەوانەی نەماون
        foreach (var unit in product.ProductUnits.ToList())
        {
            if (!unit.IsDeleted && !kept.Contains(unit.Id))
            {
                unit.IsDeleted = true;
                unit.DeletedAt = now;
            }
        }
    }

    // =========================================================
    // SYNCHRONIZE BARCODES
    // =========================================================

    private static void SynchronizeBarcodes(
        ApplicationDbContext context,
        Product product,
        List<ProductBarcodeDto> requestedBarcodes)
    {
        var now = DateTime.UtcNow;

        var reservedIds =
            requestedBarcodes
                .Where(b => b.Id.HasValue)
                .Select(b => b.Id!.Value)
                .ToHashSet();

        var kept = new HashSet<Guid>();

        foreach (var barcodeDto in requestedBarcodes)
        {
            var value = barcodeDto.Barcode.Trim();
            var barcodeName = barcodeDto.Name.Trim();

            ProductBarcode? existing = null;

            // 1) بەپێی Id
            if (barcodeDto.Id.HasValue)
            {
                existing =
                    product.ProductBarcodes.FirstOrDefault(
                        b => b.Id == barcodeDto.Id.Value);
            }

            // 2) بەپێی نرخی بارکۆد (چالاک یان سڕاوە)
            existing ??=
                product.ProductBarcodes.FirstOrDefault(
                    b =>
                        string.Equals(
                            b.Barcode, value,
                            StringComparison.OrdinalIgnoreCase) &&
                        !reservedIds.Contains(b.Id) &&
                        !kept.Contains(b.Id));

            if (existing is not null)
            {
                existing.Name = barcodeName;
                existing.Barcode = value;
                existing.IsDeleted = false;
                existing.DeletedAt = null;

                kept.Add(existing.Id);
                continue;
            }

            // 3) نوێ
            var newBarcode = new ProductBarcode
            {
                Id = Guid.NewGuid(),
                ProductId = product.Id,
                Name = barcodeName,
                Barcode = value,
                IsDeleted = false
            };

            context.Entry(newBarcode).State = EntityState.Added;

            kept.Add(newBarcode.Id);
        }

        foreach (var barcode in product.ProductBarcodes.ToList())
        {
            if (!barcode.IsDeleted && !kept.Contains(barcode.Id))
            {
                barcode.IsDeleted = true;
                barcode.DeletedAt = now;
            }
        }
    }

    // =========================================================
    // UPDATE PRODUCT IMAGE PATH
    // =========================================================

    public async Task UpdateProductImagePathAsync(
        Guid id,
        string? imagePath,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var product =
            await context.Products.FirstOrDefaultAsync(
                p => p.Id == id && !p.IsDeleted,
                cancellationToken);

        if (product is null)
        {
            throw new InvalidOperationException(
                "بەرهەم نەدۆزرایەوە.");
        }

        product.MainImagePath = string.IsNullOrWhiteSpace(imagePath)
            ? null
            : imagePath.Trim();

        await SaveAsync(context, cancellationToken);
    }

    // =========================================================
    // DELETE PRODUCT
    // =========================================================

    public async Task DeleteProductAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var product =
            await context.Products
                .Include(p => p.ProductUnits)
                .Include(p => p.ProductBarcodes)
                .FirstOrDefaultAsync(
                    p => p.Id == id && !p.IsDeleted,
                    cancellationToken);

        if (product is null)
            throw new InvalidOperationException(
                "بەرهەم نەدۆزرایەوە.");

        var deletedAt = DateTime.UtcNow;

        product.IsDeleted = true;
        product.DeletedAt = deletedAt;

        foreach (var unit in product.ProductUnits.Where(u => !u.IsDeleted))
        {
            unit.IsDeleted = true;
            unit.DeletedAt = deletedAt;
        }

        foreach (var barcode in product.ProductBarcodes.Where(b => !b.IsDeleted))
        {
            barcode.IsDeleted = true;
            barcode.DeletedAt = deletedAt;
        }

        await SaveAsync(context, cancellationToken);
    }

    // =========================================================
    // GET PRODUCTS
    // =========================================================

    public async Task<(List<ProductDto> Items, int TotalCount)>
        GetProductsAsync(
            string? searchTerm = null,
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        if (pageNumber < 1)
            pageNumber = 1;

        if (pageSize < 1)
            pageSize = 10;

        pageSize = Math.Min(pageSize, MaxPageSize);

        var query =
            context.Products
                .AsNoTracking()
                .Where(p => !p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var search = searchTerm.Trim();

            query =
                query.Where(
                    p =>
                        p.Name.Contains(search) ||

                        (p.SKU != null && p.SKU.Contains(search)) ||

                        p.ProductBarcodes.Any(
                            b =>
                                !b.IsDeleted &&
                                (b.Barcode.Contains(search) ||
                                 b.Name.Contains(search))));
        }

        var totalCount =
            await query.CountAsync(cancellationToken);

        var items =
            await query
                .OrderBy(p => p.Name)
                .ThenBy(p => p.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(ToDto)
                .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    // =========================================================
    // GET PRODUCT BY ID
    // =========================================================

    public async Task<ProductDto?> GetProductByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Products
            .AsNoTracking()
            .Where(p => p.Id == id && !p.IsDeleted)
            .Select(ToDto)
            .FirstOrDefaultAsync(cancellationToken);
    }

    // =========================================================
    // GET PRODUCT BY CODE
    // =========================================================

    public async Task<ProductDto?> GetProductByCodeAsync(
        string code,
        Guid? excludeProductId = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code))
            return null;

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var normalizedCode = code.Trim();

        var query =
            context.Products
                .AsNoTracking()
                .Where(
                    p =>
                        !p.IsDeleted &&
                        (
                            p.SKU == normalizedCode ||

                            p.ProductBarcodes.Any(
                                b =>
                                    !b.IsDeleted &&
                                    b.Barcode == normalizedCode)
                        ));

        if (excludeProductId.HasValue)
        {
            query =
                query.Where(p => p.Id != excludeProductId.Value);
        }

        return await query
            .OrderBy(p => p.Id)
            .Select(ToDto)
            .FirstOrDefaultAsync(cancellationToken);
    }

    // =========================================================
    // DATABASE VALIDATION HELPERS
    // =========================================================

    private static async Task<Guid> ValidateCategoryAsync(
        ApplicationDbContext context,
        Guid? categoryId,
        CancellationToken cancellationToken)
    {
        if (!categoryId.HasValue || categoryId.Value == Guid.Empty)
        {
            throw new InvalidOperationException(
                "پۆلی بەرهەم پێویستە.");
        }

        var exists =
            await context.Categories.AnyAsync(
                c =>
                    c.Id == categoryId.Value &&
                    !c.IsDeleted &&
                    c.IsActive,
                cancellationToken);

        if (!exists)
        {
            throw new InvalidOperationException(
                "پۆلی هەڵبژێردراو بەردەست نییە.");
        }

        return categoryId.Value;
    }

    private static async Task ValidateUnitsExistAsync(
        ApplicationDbContext context,
        List<ProductUnitDto> units,
        CancellationToken cancellationToken)
    {
        var unitIds =
            units
                .Select(u => u.UnitId!.Value)
                .Distinct()
                .ToList();

        // ئەگەر DbSet ی یەکەکانت ناوی تر هەیە (نەک Units) لێرە بیگۆڕە
        var existingCount =
            await context.Units
                .Where(u => unitIds.Contains(u.Id))
                .CountAsync(cancellationToken);

        if (existingCount != unitIds.Count)
        {
            throw new InvalidOperationException(
                "یەکەیەکی هەڵبژێردراو بەردەست نییە.");
        }
    }

    private static async Task ValidateCodesAvailableAsync(
        ApplicationDbContext context,
        string? sku,
        List<ProductBarcodeDto> barcodes,
        Guid? excludeProductId,
        CancellationToken cancellationToken)
    {
        var excludeId = excludeProductId ?? Guid.Empty;

        var barcodeValues =
            barcodes
                .Select(x => x.Barcode)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

        // SKU لەگەڵ SKU ی بەرهەمێکی تر
        if (!string.IsNullOrWhiteSpace(sku))
        {
            var skuExists =
                await context.Products.AnyAsync(
                    p =>
                        !p.IsDeleted &&
                        p.Id != excludeId &&
                        p.SKU == sku,
                    cancellationToken);

            if (skuExists)
            {
                throw new InvalidOperationException(
                    "ئەم SKU ـە پێشتر بەکارهاتووە.");
            }

            // SKU لەگەڵ بارکۆدی بەرهەمێکی تر
            var skuUsedAsBarcode =
                await context.ProductBarcodes.AnyAsync(
                    b =>
                        !b.IsDeleted &&
                        b.ProductId != excludeId &&
                        b.Barcode == sku,
                    cancellationToken);

            if (skuUsedAsBarcode)
            {
                throw new InvalidOperationException(
                    $"ئەم SKU ـە پێشتر وەک بارکۆدی بەرهەمێکی تر بەکارهاتووە: {sku}");
            }
        }

        if (barcodeValues.Count == 0)
            return;

        // بارکۆد لەگەڵ بارکۆدی بەرهەمێکی تر
        var existingBarcode =
            await context.ProductBarcodes
                .Where(
                    b =>
                        !b.IsDeleted &&
                        b.ProductId != excludeId &&
                        barcodeValues.Contains(b.Barcode))
                .Select(b => b.Barcode)
                .FirstOrDefaultAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(existingBarcode))
        {
            throw new InvalidOperationException(
                $"ئەم بارکۆدە پێشتر بۆ بەرهەمێکی تر بەکارهاتووە: {existingBarcode}");
        }

        // بارکۆد لەگەڵ SKU ی بەرهەمێکی تر
        var barcodeUsedAsSku =
            await context.Products
                .Where(
                    p =>
                        !p.IsDeleted &&
                        p.Id != excludeId &&
                        p.SKU != null &&
                        barcodeValues.Contains(p.SKU))
                .Select(p => p.SKU)
                .FirstOrDefaultAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(barcodeUsedAsSku))
        {
            throw new InvalidOperationException(
                $"ئەم بارکۆدە پێشتر وەک SKU ی بەرهەمێکی تر بەکارهاتووە: {barcodeUsedAsSku}");
        }
    }

    // =========================================================
    // SAVE (بە گۆڕینی هەڵەی unique index بۆ پەیامی جوان)
    // =========================================================

    private static async Task SaveAsync(
        ApplicationDbContext context,
        CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            throw new InvalidOperationException(
                "SKU، بارکۆد یان یەکەیەک پێشتر بەکارهاتووە. تکایە دووبارە هەوڵبدەرەوە.");
        }
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
    {
        var message = ex.InnerException?.Message;

        return message is not null &&
               (message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) ||
                message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase));
    }

    // =========================================================
    // NORMALIZE
    // =========================================================

    private static string NormalizeText(string? value)
    {
        return value?.Trim() ?? string.Empty;
    }

    private static string? NormalizeNullableText(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return value.Trim();
    }

    private static string? NormalizeSku(string? sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            return null;

        return sku.Trim();
    }

    private static List<ProductBarcodeDto> NormalizeBarcodes(
        IEnumerable<ProductBarcodeDto>? barcodes)
    {
        if (barcodes is null)
            return new List<ProductBarcodeDto>();

        return barcodes
            .Where(b => !string.IsNullOrWhiteSpace(b.Barcode))
            .Select(b => new ProductBarcodeDto
            {
                Id = b.Id,
                Name = b.Name?.Trim() ?? string.Empty,
                Barcode = b.Barcode.Trim()
            })
            .ToList();
    }

    // =========================================================
    // VALIDATION (بێ داتابەیس)
    // =========================================================

    private static void ValidateSkuOrBarcode(
        string? sku,
        List<ProductBarcodeDto> barcodes)
    {
        var hasSku = !string.IsNullOrWhiteSpace(sku);
        var hasBarcode = barcodes.Any(b => !string.IsNullOrWhiteSpace(b.Barcode));

        if (!hasSku && !hasBarcode)
        {
            throw new InvalidOperationException(
                "پێویستە SKU یان لانیکەم یەک بارکۆد تۆمار بکرێت.");
        }

        foreach (var barcode in barcodes)
        {
            if (string.IsNullOrWhiteSpace(barcode.Name))
            {
                throw new InvalidOperationException(
                    "ناوی بارکۆد پێویستە.");
            }
        }
    }

    private static void ValidateDuplicateBarcodes(
        List<ProductBarcodeDto> barcodes)
    {
        var duplicates =
            barcodes
                .Where(b => !string.IsNullOrWhiteSpace(b.Barcode))
                .GroupBy(b => b.Barcode.Trim(), StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

        if (duplicates.Count > 0)
        {
            throw new InvalidOperationException(
                $"بارکۆدی دووبارەکراوە: {duplicates.First()}");
        }
    }

    private static void ValidateUnits(List<ProductUnitDto>? units)
    {
        if (units is null || units.Count == 0)
        {
            throw new InvalidOperationException(
                "لانیکەم یەک یەکەی بەرهەم پێویستە.");
        }

        // هەموو یەکەکان دەبێت UnitId یان هەبێت (پێش گرووپکردن)
        foreach (var unit in units)
        {
            if (!unit.UnitId.HasValue || unit.UnitId.Value == Guid.Empty)
            {
                throw new InvalidOperationException(
                    "یەکەی بەرهەم پێویستە.");
            }
        }

        var hasDuplicateUnit =
            units
                .GroupBy(u => u.UnitId!.Value)
                .Any(g => g.Count() > 1);

        if (hasDuplicateUnit)
        {
            throw new InvalidOperationException(
                "ناتوانیت هەمان یەکە زیاتر لە جارێک بۆ بەرهەمەکە دابنێیت.");
        }

        if (units.Count(u => u.IsBaseUnit) != 1)
        {
            throw new InvalidOperationException(
                "دەبێت تەنها یەک یەکەی بنەڕەتی هەبێت.");
        }

        foreach (var unit in units)
        {
            if (unit.ConversionFactor <= 0)
            {
                throw new InvalidOperationException(
                    "فاکتەری گۆڕین دەبێت لە صفر گەورەتر بێت.");
            }

            if (unit.IsBaseUnit && unit.ConversionFactor != 1)
            {
                throw new InvalidOperationException(
                    "فاکتەری گۆڕینی یەکەی بنەڕەتی دەبێت 1 بێت.");
            }

            if (unit.CostPrice < 0)
            {
                throw new InvalidOperationException(
                    "نرخی کڕین ناتوانێت کەمتر لە صفر بێت.");
            }

            if (unit.SellingPrice < 0)
            {
                throw new InvalidOperationException(
                    "نرخی فرۆشتن ناتوانێت کەمتر لە صفر بێت.");
            }
        }
    }
}