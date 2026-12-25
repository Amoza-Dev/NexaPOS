using Microsoft.AspNetCore.Identity;
using NexaPOS.Domain.Entities;
using NexaPOS.Domain.Entities.CashBoxEntities;

namespace NexaPOS.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public Guid? BranchId { get; set; }

    public virtual Branch? Branch { get; set; }

    // Default CashBox
    public Guid? DefaultCashBoxId { get; set; }

    public virtual CashBox? DefaultCashBox { get; set; }
}

