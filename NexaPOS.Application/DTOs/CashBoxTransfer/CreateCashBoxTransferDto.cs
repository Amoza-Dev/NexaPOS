namespace NexaPOS.Application.DTOs.CashBoxTransfer;

public class CreateCashBoxTransferDto
{
    public Guid FromCashBoxId { get; set; }
    public Guid ToCashBoxId { get; set; }

    // The user enters only the amount leaving the source cashbox.
    // Destination amount and exchange rate are resolved by the service.
    public decimal FromAmount { get; set; }

    public DateTime TransferDate { get; set; }

    public string? Description { get; set; }
    public string? Note { get; set; }
}
