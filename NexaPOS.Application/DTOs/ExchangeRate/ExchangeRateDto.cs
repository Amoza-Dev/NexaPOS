namespace NexaPOS.Application.DTOs.ExchangeRate;

public class ExchangeRateDto
{
    public Guid Id { get; set; }
    public Guid FromCurrencyId { get; set; }
    public string FromCurrencyName { get; set; } = string.Empty;
    public string FromCurrencyCode { get; set; } = string.Empty;

    public Guid ToCurrencyId { get; set; }
    public string ToCurrencyName { get; set; } = string.Empty;
    public string ToCurrencyCode { get; set; } = string.Empty;

    public decimal Rate { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateExchangeRateDto
{
    public Guid FromCurrencyId { get; set; }
    public Guid ToCurrencyId { get; set; }
    public decimal Rate { get; set; }
}
public class UpdateExchangeRateDto
{
    public Guid Id { get; set; }

    public decimal Rate { get; set; }
}