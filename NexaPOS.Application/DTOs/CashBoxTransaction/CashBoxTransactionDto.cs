
using NexaPOS.Domain.Enums;

namespace NexaPOS.Application.DTOs.CashBoxTransaction;

public class CashBoxTransactionDto
{
    public Guid Id { get; set; }

    public Guid CashBoxId { get; set; }
    public string CashBoxName { get; set; } = string.Empty;

    public CashBoxTransactionType TransactionType { get; set; }

    public string TransactionNumber { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public decimal? OriginalAmount { get; set; }

    public Guid? OriginalCurrencyId { get; set; }
    public string? OriginalCurrencyCode { get; set; }

    public decimal? ExchangeRate { get; set; }

    public DateTime TransactionDate { get; set; }

    public string? Description { get; set; }

    public string? Note { get; set; }

    public string? InvoiceNumber { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }
}
