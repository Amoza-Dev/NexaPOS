using NexaPOS.Domain.Common;

namespace NexaPOS.Domain.Entities;

public class ExchangeRate : AuditableEntity
{
    public Guid FromCurrencyId { get; set; }

    public Guid ToCurrencyId { get; set; }

    public decimal Rate { get; set; }

    public Currency FromCurrency { get; set; } = null!;

    public Currency ToCurrency { get; set; } = null!;
}