using NexaPOS.Domain.Common;

namespace NexaPOS.Domain.Entities
{
    public class ExchangeRateHistory : AuditableEntity
    {
        // شناسی ئەو نرخەی گۆڕانکاری بەسەردا هاتووە
        public Guid ExchangeRateId { get; set; }
        public ExchangeRate ExchangeRate { get; set; } = null!;

        public Guid FromCurrencyId { get; set; }
        public Guid ToCurrencyId { get; set; }

        // نرخی پێشوو
        public decimal OldRate { get; set; }

        // نرخی نوێ
        public decimal NewRate { get; set; }

        // هۆکار یان تێبینی بۆ گۆڕانکارییەکە (ئەگەر پێویست بکات)
        public string? Note { get; set; }
    }
}