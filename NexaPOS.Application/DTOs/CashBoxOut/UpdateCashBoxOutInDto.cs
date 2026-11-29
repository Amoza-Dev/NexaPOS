using NexaPOS.Domain.Enums;

namespace NexaPOS.Application.DTOs.CashBoxOutIn
{
    public class UpdateCashBoxOutInDto
    {
        public Guid Id { get; set; }

        public Guid CashBoxId { get; set; }

        public CashBoxTransactionType Type { get; set; }

        public decimal Amount { get; set; }

        public DateOnly TransactionDate { get; set; }

        public string? Note { get; set; }
    }
}