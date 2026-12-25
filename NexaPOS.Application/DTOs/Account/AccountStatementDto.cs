using NexaPOS.Domain.Enums;

namespace NexaPOS.Application.DTOs.Account;

public class AccountStatementDto
{
    public int RowNumber { get; set; }

    public Guid TransactionId { get; set; }

    public string? ReferenceNumber { get; set; }

    public DateTime Date { get; set; }

    public FinancialTransactionType TransactionType { get; set; }

    public string? Description { get; set; }

    // Converted Amount - Account Currency
    public decimal Amount { get; set; }

    // Original Transaction Currency
    public decimal OriginalAmount { get; set; }

    public Guid OriginalCurrencyId { get; set; }

    public string OriginalCurrencyCode { get; set; } = string.Empty;

    public decimal ExchangeRate { get; set; }

    public string Direction { get; set; } = string.Empty;

    public string? CreatedBy { get; set; }

    // Balance - Account Currency
    public decimal Balance { get; set; }

    public Guid CurrencyId { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public string? UserName { get; set; }
}