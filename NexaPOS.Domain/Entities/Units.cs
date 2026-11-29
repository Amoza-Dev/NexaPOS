using NexaPOS.Domain.Common;

namespace NexaPOS.Domain.Entities;

public class Unit : AuditableEntity
{
    public required string Name { get; set; } // بۆ نموونە: دانە، کارتۆن، کیلۆ
    public required string Symbol { get; set; } // بۆ نموونە: pcs، box، kg
    public bool IsActive { get; set; } = true;

    // پەیوەندی لەگەڵ بەرهەمەکان
    public ICollection<ProductUnit> ProductUnits { get; set; } = new List<ProductUnit>();
}