namespace NexaPOS.Application.DTOs.Product;

public class ProductDto
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public string? SKU { get; set; }

    public string? Description { get; set; }

    public Guid? CategoryId { get; set; }

    public decimal MinimumStock { get; set; }

    public string? MainImagePath { get; set; }

    public bool IsActive { get; set; }

    public List<ProductUnitDto> Units { get; set; } = new();

    public List<ProductBarcodeDto> Barcodes { get; set; } = new();
}


public class CreateProductDto
{
    public required string Name { get; set; }

    public string? SKU { get; set; }

    public string? Description { get; set; }

    public Guid? CategoryId { get; set; }

    public decimal MinimumStock { get; set; }

    public List<ProductUnitDto> Units { get; set; } = new();

    public List<ProductBarcodeDto> Barcodes { get; set; } = new();
}


public class UpdateProductDto
{
    public required string Name { get; set; }

    public string? SKU { get; set; }

    public string? Description { get; set; }

    public Guid? CategoryId { get; set; }

    public decimal MinimumStock { get; set; }

    public bool IsActive { get; set; }

    public List<ProductUnitDto> Units { get; set; } = new();

    public List<ProductBarcodeDto> Barcodes { get; set; } = new();
}
