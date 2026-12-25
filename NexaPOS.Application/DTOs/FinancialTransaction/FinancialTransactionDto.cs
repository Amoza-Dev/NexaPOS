using NexaPOS.Domain.Enums;

namespace NexaPOS.Application.DTOs.FinancialTransaction;

public class FinancialTransactionDto
{
    public Guid Id { get; set; }

    public Guid AccountId { get; set; }
    public string AccountName { get; set; } = string.Empty;

    // Original transaction amount and currency
    public decimal OriginalAmount { get; set; }

    public Guid OriginalCurrencyId { get; set; }
    public string OriginalCurrencyCode { get; set; } = string.Empty;

    // Converted amount in the account's currency
    public decimal Amount { get; set; }

    public decimal ExchangeRate { get; set; }

    public FinancialTransactionType Type { get; set; }

    public string? ReferenceNumber { get; set; }
    public string? Description { get; set; }
    public Guid? ReferenceId { get; set; }

    public DateTime Date { get; set; }

    public string? CreatedBy { get; set; }
}