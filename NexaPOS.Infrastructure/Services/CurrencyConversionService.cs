
using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.Interfaces;
using NexaPOS.Infrastructure.Persistence;

namespace NexaPOS.Infrastructure.Services;

public class CurrencyConversionService : ICurrencyConversionService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public CurrencyConversionService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<decimal> GetExchangeRateAsync(
        Guid fromCurrencyId,
        Guid toCurrencyId,
        CancellationToken cancellationToken = default)
    {
        if (fromCurrencyId == Guid.Empty || toCurrencyId == Guid.Empty)
            throw new InvalidOperationException("Currency is required.");

        // Same currency: no conversion is needed.
        if (fromCurrencyId == toCurrencyId)
            return 1m;

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var currencies = await context.Currencies
            .AsNoTracking()
            .Where(c =>
                !c.IsDeleted &&
                c.IsActive &&
                (c.Id == fromCurrencyId || c.Id == toCurrencyId))
            .ToListAsync(cancellationToken);

        var fromCurrency = currencies
            .FirstOrDefault(c => c.Id == fromCurrencyId);

        var toCurrency = currencies
            .FirstOrDefault(c => c.Id == toCurrencyId);

        if (fromCurrency == null || toCurrency == null)
            throw new InvalidOperationException(
                "One or both currencies are not active or do not exist.");

        var baseCurrenciesCount = await context.Currencies
            .AsNoTracking()
            .CountAsync(
                c => !c.IsDeleted && c.IsActive && c.IsBaseCurrency,
                cancellationToken);

        if (baseCurrenciesCount != 1)
            throw new InvalidOperationException(
                "Exactly one active base currency must exist.");

        var fromRate = await GetCurrencyRateAsync(
            context,
            fromCurrency,
            cancellationToken);

        var toRate = await GetCurrencyRateAsync(
            context,
            toCurrency,
            cancellationToken);

        if (toRate <= 0)
            throw new InvalidOperationException(
                "Destination currency exchange rate must be greater than zero.");

        return Math.Round(
            fromRate / toRate,
            12,
            MidpointRounding.AwayFromZero);
    }

    public async Task<decimal> ConvertAsync(
        decimal amount,
        Guid fromCurrencyId,
        Guid toCurrencyId,
        CancellationToken cancellationToken = default)
    {
        if (amount < 0)
            throw new InvalidOperationException(
                "Amount cannot be negative.");

        if (fromCurrencyId == Guid.Empty || toCurrencyId == Guid.Empty)
            throw new InvalidOperationException("Currency is required.");

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var currencies = await context.Currencies
            .AsNoTracking()
            .Where(c =>
                !c.IsDeleted &&
                c.IsActive &&
                (c.Id == fromCurrencyId || c.Id == toCurrencyId))
            .ToListAsync(cancellationToken);

        var fromCurrency = currencies
            .FirstOrDefault(c => c.Id == fromCurrencyId);

        var toCurrency = currencies
            .FirstOrDefault(c => c.Id == toCurrencyId);

        if (fromCurrency == null || toCurrency == null)
            throw new InvalidOperationException(
                "One or both currencies are not active or do not exist.");

        // Same currency: return the same amount with destination precision.
        if (fromCurrencyId == toCurrencyId)
        {
            return Math.Round(
                amount,
                toCurrency.DecimalPlaces,
                MidpointRounding.AwayFromZero);
        }

        var exchangeRate = await GetExchangeRateAsync(
            fromCurrencyId,
            toCurrencyId,
            cancellationToken);

        return Math.Round(
            amount * exchangeRate,
            toCurrency.DecimalPlaces,
            MidpointRounding.AwayFromZero);
    }

    public async Task<decimal> GetConvertedAmountAsync(
        decimal amount,
        Guid fromCurrencyId,
        Guid toCurrencyId,
        CancellationToken cancellationToken = default)
    {
        return await ConvertAsync(
            amount,
            fromCurrencyId,
            toCurrencyId,
            cancellationToken);
    }

    private static async Task<decimal> GetCurrencyRateAsync(
        ApplicationDbContext context,
        Domain.Entities.Currency currency,
        CancellationToken cancellationToken)
    {
        // Base currency always has rate 1.
        if (currency.IsBaseCurrency)
            return 1m;

        var rate = await context.ExchangeRates
            .AsNoTracking()
            .Where(r =>
                !r.IsDeleted &&
                r.CurrencyId == currency.Id)
            .Select(r => (decimal?)r.Rate)
            .FirstOrDefaultAsync(cancellationToken);

        if (!rate.HasValue || rate.Value <= 0)
            throw new InvalidOperationException(
                $"Exchange rate for {currency.Code} is not available.");

        return rate.Value;
    }
}
