namespace NexaPOS.Application.DTOs.ExchangeRate;

public class ExchangeRateHistoryDto
{
    public Guid Id { get; set; }

    public Guid ExchangeRateId { get; set; }

    public string FromCurrencyCode { get; set; } = string.Empty;

    public string ToCurrencyCode { get; set; } = string.Empty;

    public decimal OldRate { get; set; }

    public decimal NewRate { get; set; }

    public DateTime ChangedAt { get; set; }

    public string? UserName { get; set; }

    public string? Note { get; set; }
}

public class CreateExchangeRateHistoryDto
{
    public Guid ExchangeRateId { get; set; }

    public decimal OldRate { get; set; }

    public decimal NewRate { get; set; }

    public string? Note { get; set; }
}