
namespace NexaPOS.Application.DTOs.ExchangeRate;

public class ExchangeRateDto
{
    public Guid Id { get; set; }

    public Guid CurrencyId { get; set; }
    public string CurrencyName { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = string.Empty;

    public decimal Rate { get; set; }

    public DateTime CreatedAt { get; set; }
}

public class CreateExchangeRateDto
{
    public Guid CurrencyId { get; set; }

    public decimal Rate { get; set; }
}

public class UpdateExchangeRateDto
{
    public Guid Id { get; set; }

    public decimal Rate { get; set; }
}
