using NexaPOS.Domain.Common;

namespace NexaPOS.Domain.Entities;

public class Product : AuditableEntity
{
    public required string Name { get; set; }
    public string? SKU { get; set; }
    public string? Description { get; set; }

    public Guid CategoryId { get; set; }
    public virtual Category? Category { get; set; }

    public bool IsActive { get; set; } = true;
    public decimal MinimumStock { get; set; } = 0;

    public string? MainImagePath { get; set; }
    public virtual ICollection<ProductUnit> ProductUnits { get; set; } = new List<ProductUnit>();
    public virtual ICollection<ProductBarcode> ProductBarcodes { get; set; } = new List<ProductBarcode>();
}

