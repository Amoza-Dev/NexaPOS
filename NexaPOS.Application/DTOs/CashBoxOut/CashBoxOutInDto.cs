using NexaPOS.Domain.Enums;

namespace NexaPOS.Application.DTOs.CashBoxOutIn
{
    public class CashBoxOutInDto
    {
        public Guid Id { get; set; }

        public Guid CashBoxId { get; set; }
        public string CashBoxName { get; set; } = string.Empty;

        public CashBoxTransactionType Type { get; set; }

        public string TransactionNumber { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public DateOnly TransactionDate { get; set; }

        public string? Note { get; set; }

        public DateTime CreatedAt { get; set; }
        public string? CreatedByName { get; set; }
    }
}