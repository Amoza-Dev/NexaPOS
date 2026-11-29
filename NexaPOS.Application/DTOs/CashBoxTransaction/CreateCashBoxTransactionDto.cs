
using NexaPOS.Domain.Enums;

namespace NexaPOS.Application.DTOs.CashBoxTransaction;

public class CreateCashBoxTransactionDto
{
    public Guid CashBoxId { get; set; }

    public CashBoxTransactionType TransactionType { get; set; }

    public decimal Amount { get; set; }

    public decimal? OriginalAmount { get; set; }

    public Guid? OriginalCurrencyId { get; set; }

    public decimal? ExchangeRate { get; set; }

    public DateTime TransactionDate { get; set; }

    public string? Description { get; set; }

    public string? Note { get; set; }

    public string? InvoiceNumber { get; set; }
}
