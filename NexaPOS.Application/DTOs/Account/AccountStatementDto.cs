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

    public decimal Amount { get; set; }

    public string Direction { get; set; } = string.Empty;

    public string? CreatedBy { get; set; }

    public decimal Balance { get; set; }

    public Guid CurrencyId { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public string? UserName { get; set; }

}