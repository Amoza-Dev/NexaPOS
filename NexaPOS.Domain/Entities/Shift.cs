
using NexaPOS.Domain.Common;

namespace NexaPOS.Domain.Entities;

public class Shift : AuditableEntity
{
    public required string Name { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public string? ManagerName { get; set; }

    public Guid BranchId { get; set; }

    public virtual Branch Branch { get; set; } = null!;
}
