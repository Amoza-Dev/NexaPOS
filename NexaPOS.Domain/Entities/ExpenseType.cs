
using NexaPOS.Domain.Common;

namespace NexaPOS.Domain.Entities;

public class ExpenseType : AuditableEntity
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
