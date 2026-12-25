namespace NexaPOS.Application.DTOs.Account;

public class AccountStatementSummaryDto
{
    // Account Base Currency
    public Guid CurrencyId { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public decimal OpeningBalance { get; set; }

    public decimal TotalIncoming { get; set; }

    public decimal TotalOutgoing { get; set; }

    public decimal ClosingBalance { get; set; }
}