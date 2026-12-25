
using NexaPOS.Domain.Common;
using NexaPOS.Domain.Enums;

namespace NexaPOS.Domain.Entities;

public class FinancialTransaction : AuditableEntity
{
    public Guid AccountId { get; set; }
    public virtual Account? Account { get; set; }

    // ORIGINAL CURRENCY
    public Guid OriginalCurrencyId { get; set; }
    public virtual Currency? OriginalCurrency { get; set; }

    // AMOUNTS
    public decimal OriginalAmount { get; set; }
    public decimal Amount { get; set; }

    // EXCHANGE RATE
    public decimal ExchangeRate { get; set; }

    public FinancialTransactionType Type { get; set; }

    public string? ReferenceNumber { get; set; }
    public string? Description { get; set; }
    public Guid? ReferenceId { get; set; }

    public DateTime Date { get; set; } = DateTime.UtcNow;
}
