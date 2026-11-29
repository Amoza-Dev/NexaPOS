using NexaPOS.Application.Interfaces;

namespace NexaPOS.Infrastructure.Services;

public class CurrencyState : ICurrencyState
{
    private string _baseCurrencyCode = string.Empty;

    public string BaseCurrencyCode =>
        _baseCurrencyCode;

    public event Action? OnChange;

    public void SetBaseCurrency(string code)
    {
        _baseCurrencyCode = code;

        NotifyChange();
    }

    public void NotifyChange()
    {
        OnChange?.Invoke();
    }
}