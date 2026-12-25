using NexaPOS.Domain.Common;

namespace NexaPOS.Domain.Entities;

public class ExchangeRate : AuditableEntity
{
    public Guid CurrencyId { get; set; }

    public decimal Rate { get; set; }

    public Currency Currency { get; set; } = null!;
}