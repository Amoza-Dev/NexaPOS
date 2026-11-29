using NexaPOS.Domain.Common;

namespace NexaPOS.Domain.Entities;

public class ProductBarcode : AuditableEntity
{
    public required string Name { get; set; }
    public required string Barcode { get; set; }

    public Guid ProductId { get; set; }
    public virtual Product? Product { get; set; }
}