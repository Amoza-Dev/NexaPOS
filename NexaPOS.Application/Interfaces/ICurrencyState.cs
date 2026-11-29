namespace NexaPOS.Application.Interfaces;

public interface ICurrencyState
{
    string BaseCurrencyCode { get; }

    event Action? OnChange;

    void SetBaseCurrency(string code);

    void NotifyChange();
}