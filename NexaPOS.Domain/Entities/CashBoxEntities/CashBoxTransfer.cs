using NexaPOS.Domain.Common;

namespace NexaPOS.Domain.Entities.CashBoxEntities;

public class CashBoxTransfer : AuditableEntity
{
    public Guid FromCashBoxId { get; set; }
    public CashBox FromCashBox { get; set; } = null!;

    public Guid ToCashBoxId { get; set; }
    public CashBox ToCashBox { get; set; } = null!;

    public Guid CurrencyId { get; set; }
    public Currency Currency { get; set; } = null!;

    public string TransferNumber { get; set; } = string.Empty;

    public decimal FromAmount { get; set; }
    public decimal ToAmount { get; set; }

    public decimal ExchangeRate { get; set; }

    public DateTime TransferDate { get; set; }

    public string? Description { get; set; }
    public string? Note { get; set; }
}