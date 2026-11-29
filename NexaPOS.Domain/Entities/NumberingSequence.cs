using NexaPOS.Domain.Common;
using NexaPOS.Domain.Enums;

namespace NexaPOS.Domain.Entities;

public class NumberingSequence : AuditableEntity
{
    public Guid BranchId { get; set; }

    public NumberingType NumberingType { get; set; }

    public int CurrentNumber { get; set; } = 100000;

    public virtual Branch Branch { get; set; } = null!;
}