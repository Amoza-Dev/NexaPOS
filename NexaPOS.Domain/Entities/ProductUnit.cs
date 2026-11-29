using NexaPOS.Domain.Common;

namespace NexaPOS.Domain.Entities;

public class ProductUnit : AuditableEntity
{
    public Guid ProductId { get; set; }
    public virtual Product? Product { get; set; }

    public Guid UnitId { get; set; }
    public virtual Unit? Unit { get; set; }

    public decimal ConversionFactor { get; set; } = 1;
    public bool IsBaseUnit { get; set; }

    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
}


