using System;
using System.Threading;
using System.Threading.Tasks;

namespace NexaPOS.Application.Interfaces;

public interface ICurrencyConversionService
{
    Task<decimal> GetExchangeRateAsync(
        Guid fromCurrencyId,
        Guid toCurrencyId,
        CancellationToken cancellationToken = default);

    Task<decimal> ConvertAsync(
        decimal amount,
        Guid fromCurrencyId,
        Guid toCurrencyId,
        CancellationToken cancellationToken = default);

    Task<decimal> GetConvertedAmountAsync(
        decimal amount,
        Guid fromCurrencyId,
        Guid toCurrencyId,
        CancellationToken cancellationToken = default);
}