using NexaPOS.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexaPOS.Domain.Entities.CashBoxEntities
{
    public class CashBox:AuditableEntity
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public Guid BranchId { get; set; }
        public virtual Branch Branch { get; set; } = null!;
        public Guid CurrencyId { get; set; }
        public virtual Currency Currency { get; set; }=null!;
        public bool IsActive { get; set; } = true;
    }
}
