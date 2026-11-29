using NexaPOS.Domain.Common;
using NexaPOS.Domain.Entities.CashBoxEntities;
using NexaPOS.Domain.Enums;
using System;

namespace NexaPOS.Domain.Entities
{
    public class CashBoxOutIn : AuditableEntity
    {
        public Guid CashBoxId { get; set; }
        public CashBoxEntities.CashBox CashBox { get; set; } = null!;

        public CashBoxTransactionType Type { get; set; }

        public string TransactionNumber { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public DateOnly TransactionDate { get; set; }

        public string? Note { get; set; }
    }
}