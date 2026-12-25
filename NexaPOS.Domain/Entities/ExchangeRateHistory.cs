
using NexaPOS.Domain.Common;

namespace NexaPOS.Domain.Entities;

public class ExchangeRateHistory : AuditableEntity
{
    public Guid ExchangeRateId { get; set; }
    public ExchangeRate ExchangeRate { get; set; } = null!;

    // نرخی پێشوو
    public decimal OldRate { get; set; }

    // نرخی نوێ
    public decimal NewRate { get; set; }

    // هۆکار یان تێبینی
    public string? Note { get; set; }
}
