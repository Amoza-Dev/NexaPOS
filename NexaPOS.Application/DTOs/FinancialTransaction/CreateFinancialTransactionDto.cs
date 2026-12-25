using NexaPOS.Domain.Enums;

namespace NexaPOS.Application.DTOs.FinancialTransaction;

public class CreateFinancialTransactionDto
{
    public Guid AccountId { get; set; }

    public Guid OriginalCurrencyId { get; set; }

    public decimal OriginalAmount { get; set; }

    public decimal ExchangeRate { get; set; }

    public FinancialTransactionType Type { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Description { get; set; }

    public Guid? ReferenceId { get; set; }

    public DateTime Date { get; set; } = DateTime.UtcNow;
}