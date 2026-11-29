namespace NexaPOS.Application.DTOs.Currency
{
    public class CurrencyDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
        public int DecimalPlaces { get; set; }
        public bool IsBaseCurrency { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateCurrencyDto
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
        public int DecimalPlaces { get; set; }
        public bool IsBaseCurrency { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateCurrencyDto : CreateCurrencyDto
    {
        public Guid Id { get; set; }
    }
}