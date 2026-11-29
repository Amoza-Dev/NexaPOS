using NexaPOS.Domain.Common;

namespace NexaPOS.Domain.Entities;

public class Branch : AuditableEntity
{
    public required string Name { get; set; }

    public int BranchCode { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public bool IsActive { get; set; } = true;

    public virtual ICollection<Storehouse> Storehouses { get; set; }
        = new List<Storehouse>();
}