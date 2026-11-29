using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.Currency;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities;
using NexaPOS.Infrastructure.Persistence;

namespace NexaPOS.Infrastructure.Services;

public class CurrencyService : ICurrencyService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public CurrencyService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    // =====================================================
    // GET ALL
    // =====================================================

    public async Task<IEnumerable<CurrencyDto>> GetAllAsync()
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Currencies
            .AsNoTracking()
            .Where(c => !c.IsDeleted)
            .OrderBy(c => c.Code)
            .Select(c => new CurrencyDto
            {
                Id = c.Id,
                Code = c.Code,
                Name = c.Name,
                Symbol = c.Symbol,
                DecimalPlaces = c.DecimalPlaces,
                IsBaseCurrency = c.IsBaseCurrency,
                IsActive = c.IsActive
            })
            .ToListAsync();
    }

    // =====================================================
    // GET BY ID
    // =====================================================

    public async Task<CurrencyDto?> GetByIdAsync(Guid id)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Currencies
            .AsNoTracking()
            .Where(c =>
                c.Id == id &&
                !c.IsDeleted)
            .Select(c => new CurrencyDto
            {
                Id = c.Id,
                Code = c.Code,
                Name = c.Name,
                Symbol = c.Symbol,
                DecimalPlaces = c.DecimalPlaces,
                IsBaseCurrency = c.IsBaseCurrency,
                IsActive = c.IsActive
            })
            .FirstOrDefaultAsync();
    }

    // =====================================================
    // CREATE
    // =====================================================

    public async Task<CurrencyDto> CreateAsync(
        CreateCurrencyDto dto)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var normalizedCode =
            dto.Code.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(normalizedCode))
        {
            throw new InvalidOperationException(
                "تکایە کۆدی دراو بنووسە.");
        }

        // -------------------------------------------------
        // Check Duplicate Code
        // -------------------------------------------------

        var codeExists = await context.Currencies
            .AnyAsync(c =>
                c.Code == normalizedCode &&
                !c.IsDeleted);

        if (codeExists)
        {
            throw new InvalidOperationException(
                "ئەم کۆدی دراوە پێشتر هەیە.");
        }

        // -------------------------------------------------
        // Set New Base Currency
        // -------------------------------------------------

        if (dto.IsBaseCurrency)
        {
            var currentBaseCurrencies =
                await context.Currencies
                    .Where(c =>
                        c.IsBaseCurrency &&
                        !c.IsDeleted)
                    .ToListAsync();

            foreach (var currency in currentBaseCurrencies)
            {
                currency.IsBaseCurrency = false;
            }

            // Save first because of unique filtered index.
            await context.SaveChangesAsync();
        }

        // -------------------------------------------------
        // Create Currency
        // -------------------------------------------------

        var currencyEntity = new Currency
        {
            Id = Guid.NewGuid(),

            Code = normalizedCode,

            Name = dto.Name.Trim(),

            Symbol = dto.Symbol.Trim(),

            DecimalPlaces = dto.DecimalPlaces,

            IsBaseCurrency = dto.IsBaseCurrency,

            IsActive = dto.IsActive
        };

        context.Currencies.Add(currencyEntity);

        await context.SaveChangesAsync();

        // -------------------------------------------------
        // Return DTO
        // -------------------------------------------------

        return new CurrencyDto
        {
            Id = currencyEntity.Id,
            Code = currencyEntity.Code,
            Name = currencyEntity.Name,
            Symbol = currencyEntity.Symbol,
            DecimalPlaces = currencyEntity.DecimalPlaces,
            IsBaseCurrency = currencyEntity.IsBaseCurrency,
            IsActive = currencyEntity.IsActive
        };
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public async Task UpdateAsync(
        UpdateCurrencyDto dto)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var currency = await context.Currencies
            .FirstOrDefaultAsync(c =>
                c.Id == dto.Id &&
                !c.IsDeleted);

        if (currency == null)
        {
            throw new KeyNotFoundException(
                "دراو نەدۆزرایەوە.");
        }

        var normalizedCode =
            dto.Code.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(normalizedCode))
        {
            throw new InvalidOperationException(
                "تکایە کۆدی دراو بنووسە.");
        }

        // -------------------------------------------------
        // Check Duplicate Code
        // -------------------------------------------------

        var codeExists = await context.Currencies
            .AnyAsync(c =>
                c.Id != dto.Id &&
                c.Code == normalizedCode &&
                !c.IsDeleted);

        if (codeExists)
        {
            throw new InvalidOperationException(
                "ئەم کۆدی دراوە پێشتر بەکارهاتووە.");
        }

        // -------------------------------------------------
        // Update Currency Information
        //
        // IsBaseCurrency is intentionally NOT changed here.
        // Use SetBaseCurrencyAsync().
        // -------------------------------------------------

        currency.Code =
            normalizedCode;

        currency.Name =
            dto.Name.Trim();

        currency.Symbol =
            dto.Symbol.Trim();

        currency.DecimalPlaces =
            dto.DecimalPlaces;

        currency.IsActive =
            dto.IsActive;

        await context.SaveChangesAsync();
    }

    // =====================================================
    // DELETE
    // =====================================================

    public async Task DeleteAsync(Guid id)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var currency = await context.Currencies
            .FirstOrDefaultAsync(c =>
                c.Id == id &&
                !c.IsDeleted);

        if (currency == null)
        {
            throw new KeyNotFoundException(
                "دراو نەدۆزرایەوە.");
        }

        // -------------------------------------------------
        // Base Currency cannot be deleted
        // -------------------------------------------------

        if (currency.IsBaseCurrency)
        {
            throw new InvalidOperationException(
                "ناتوانرێت دراوی سەرەکی بسڕدرێتەوە. " +
                "سەرەتا دراوێکی تر بکە بە دراوی سەرەکی.");
        }

        // -------------------------------------------------
        // Check Exchange Rate Usage
        // -------------------------------------------------

        var isUsedInExchangeRate =
            await context.ExchangeRates
                .AnyAsync(rate =>
                    !rate.IsDeleted &&
                    (
                        rate.FromCurrencyId == id ||
                        rate.ToCurrencyId == id
                    ));

        if (isUsedInExchangeRate)
        {
            throw new InvalidOperationException(
                "ناتوانرێت ئەم دراوە بسڕدرێتەوە چونکە " +
                "لە نرخی گۆڕینی دراو بەکارهاتووە.");
        }

        // -------------------------------------------------
        // Soft Delete
        //
        // ApplicationDbContext handles:
        // IsDeleted
        // DeletedAt
        // DeletedBy
        // UpdatedAt
        // UpdatedBy
        // -------------------------------------------------

        context.Currencies.Remove(currency);

        await context.SaveChangesAsync();
    }

    // =====================================================
    // SET BASE CURRENCY
    // =====================================================

    public async Task SetBaseCurrencyAsync(Guid id)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        // -------------------------------------------------
        // Find Selected Currency
        // -------------------------------------------------

        var selectedCurrency =
            await context.Currencies
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    !c.IsDeleted);

        if (selectedCurrency == null)
        {
            throw new KeyNotFoundException(
                "دراو نەدۆزرایەوە.");
        }

        // -------------------------------------------------
        // Base Currency must be Active
        // -------------------------------------------------

        if (!selectedCurrency.IsActive)
        {
            throw new InvalidOperationException(
                "ناتوانرێت دراوی ناچالاک " +
                "بکرێتە دراوی سەرەکی.");
        }

        // -------------------------------------------------
        // Already Base Currency
        // -------------------------------------------------

        if (selectedCurrency.IsBaseCurrency)
        {
            return;
        }

        // -------------------------------------------------
        // Remove Current Base Currency
        // -------------------------------------------------

        var currentBaseCurrencies =
            await context.Currencies
                .Where(c =>
                    c.IsBaseCurrency &&
                    c.Id != id &&
                    !c.IsDeleted)
                .ToListAsync();

        foreach (var currency in currentBaseCurrencies)
        {
            currency.IsBaseCurrency = false;
        }

        // -------------------------------------------------
        // Save first because of unique filtered index.
        // -------------------------------------------------

        await context.SaveChangesAsync();

        // -------------------------------------------------
        // Set Selected Currency as Base
        // -------------------------------------------------

        selectedCurrency.IsBaseCurrency = true;

        await context.SaveChangesAsync();
    }
}