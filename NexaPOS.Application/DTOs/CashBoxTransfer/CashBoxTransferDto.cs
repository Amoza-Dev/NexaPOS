
namespace NexaPOS.Application.DTOs.CashBoxTransfer;

public class CashBoxTransferDto
{
    public Guid Id { get; set; }

    public string TransferNumber { get; set; } = string.Empty;

    public Guid FromCashBoxId { get; set; }
    public string FromCashBoxName { get; set; } = string.Empty;

    public Guid ToCashBoxId { get; set; }
    public string ToCashBoxName { get; set; } = string.Empty;

    public Guid CurrencyId { get; set; }
    // Currency of each side can differ for cross-currency transfers.
    public string CurrencyCode { get; set; } = string.Empty;
    public string FromCurrencyCode { get; set; } = string.Empty;
    public string ToCurrencyCode { get; set; } = string.Empty;

    public decimal FromAmount { get; set; }
    public decimal ToAmount { get; set; }
    public decimal ExchangeRate { get; set; }

    public DateTime TransferDate { get; set; }

    public string? Description { get; set; }
    public string? Note { get; set; }
}
