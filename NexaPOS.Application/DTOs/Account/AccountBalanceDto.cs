namespace NexaPOS.Application.DTOs.Account;

public class AccountBalanceDto
{
    public Guid AccountId { get; set; }

    public string AccountName { get; set; } = string.Empty;

    // Account Base Currency
    public Guid CurrencyId { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public decimal TotalIncoming { get; set; }

    public decimal TotalOutgoing { get; set; }

    public decimal Balance { get; set; }

    public bool IsDebit => Balance > 0;

    public bool IsCredit => Balance < 0;

    public bool IsSettled => Balance == 0;
}