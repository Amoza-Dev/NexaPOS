using NexaPOS.Domain.Common;

namespace NexaPOS.Domain.Entities;

public class Storehouse : AuditableEntity
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public string? ManagerName { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDefault { get; set; } = false;

    public Guid? BranchId { get; set; }
    public virtual Branch? Branch { get; set; }
}

