using NexaPOS.Domain.Common;
using NexaPOS.Domain.Enums;

namespace NexaPOS.Domain.Entities;

public class FinancialTransaction : AuditableEntity
{
    public Guid AccountId { get; set; }

    public virtual Account? Account { get; set; }

    public Guid CurrencyId { get; set; }

    public virtual Currency? Currency { get; set; }

    public decimal Amount { get; set; }

    public decimal ExchangeRate { get; set; }

    public FinancialTransactionType Type { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Description { get; set; }

    public Guid? ReferenceId { get; set; }

    public DateTime Date { get; set; } = DateTime.UtcNow;
}