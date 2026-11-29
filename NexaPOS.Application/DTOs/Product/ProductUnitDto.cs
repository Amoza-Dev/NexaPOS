namespace NexaPOS.Application.DTOs.Product;

public class ProductUnitDto
{
    public Guid? Id { get; set; }

    public Guid? UnitId { get; set; }

    public decimal ConversionFactor { get; set; } = 1;

    public bool IsBaseUnit { get; set; }

    public decimal CostPrice { get; set; }

    public decimal SellingPrice { get; set; }
}