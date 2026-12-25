namespace NexaPOS.Application.DTOs.CashBoxTransfer;

public class UpdateCashBoxTransferDto
{
    public Guid Id { get; set; }

    // Editing keeps the exchange rate captured by the original transfer.
    public decimal FromAmount { get; set; }

    public DateTime TransferDate { get; set; }

    public string? Description { get; set; }
    public string? Note { get; set; }
}
