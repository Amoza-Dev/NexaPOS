using NexaPOS.Domain.Common;
using NexaPOS.Domain.Entities.CashBoxEntities;
using NexaPOS.Domain.Enums;
using System;

namespace NexaPOS.Domain.Entities.CashBoxEntities
{
    public class CashBoxTransaction:AuditableEntity
    {
        public Guid CashBoxId { get; set; }
        public virtual CashBox CashBox { get; set; } = null!;
        public CashBoxTransactionType TransactionType { get; set; }
        public required string TransactionNumber { get; set; }
        public decimal Amount { get; set; }
        public decimal? OriginalAmount { get; set; }
        public Guid? OriginalCurrencyId { get; set; }
        public virtual Currency? OriginalCurrency { get; set; }
        public decimal? ExchangeRate { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public string? InvoiceNumber { get; set; }
    }
}
