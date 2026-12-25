using NexaPOS.Domain.Enums;

namespace NexaPOS.Application.DTOs.FinancialTransaction;

public class UpdateFinancialTransactionDto
{
    public Guid Id { get; set; }

    public decimal OriginalAmount { get; set; }

    public FinancialTransactionType Type { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Description { get; set; }

    public DateTime Date { get; set; }
}