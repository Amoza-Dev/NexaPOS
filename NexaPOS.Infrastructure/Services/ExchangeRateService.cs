using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.ExchangeRate;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities;
using NexaPOS.Infrastructure.Persistence;

namespace NexaPOS.Infrastructure.Services;

public class ExchangeRateService : IExchangeRateService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public ExchangeRateService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    // =========================================================
    // Get All
    // =========================================================

    public async Task<IEnumerable<ExchangeRateDto>> GetAllAsync()
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.ExchangeRates
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.FromCurrency.Code)
            .ThenBy(x => x.ToCurrency.Code)
            .Select(x => new ExchangeRateDto
            {
                Id = x.Id,

                FromCurrencyId = x.FromCurrencyId,
                FromCurrencyName = x.FromCurrency.Name,
                FromCurrencyCode = x.FromCurrency.Code,

                ToCurrencyId = x.ToCurrencyId,
                ToCurrencyName = x.ToCurrency.Name,
                ToCurrencyCode = x.ToCurrency.Code,

                Rate = x.Rate,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();
    }

    // =========================================================
    // Get By Id
    // =========================================================

    public async Task<ExchangeRateDto?> GetByIdAsync(Guid id)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.ExchangeRates
            .AsNoTracking()
            .Where(x =>
                x.Id == id &&
                !x.IsDeleted)
            .Select(x => new ExchangeRateDto
            {
                Id = x.Id,

                FromCurrencyId = x.FromCurrencyId,
                FromCurrencyName = x.FromCurrency.Name,
                FromCurrencyCode = x.FromCurrency.Code,

                ToCurrencyId = x.ToCurrencyId,
                ToCurrencyName = x.ToCurrency.Name,
                ToCurrencyCode = x.ToCurrency.Code,

                Rate = x.Rate,
                CreatedAt = x.CreatedAt
            })
            .FirstOrDefaultAsync();
    }

    // =========================================================
    // Create
    // =========================================================

    public async Task<ExchangeRateDto> CreateAsync(
        CreateExchangeRateDto dto)
    {
        if (dto.FromCurrencyId == dto.ToCurrencyId)
        {
            throw new InvalidOperationException(
                "دراوی سەرچاوە و دراوی ئامانج نابێت هەمان دراو بن.");
        }

        if (dto.Rate <= 0)
        {
            throw new InvalidOperationException(
                "نرخی گۆڕینەوە دەبێت گەورەتر بێت لە سفر.");
        }

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        // -----------------------------------------------------
        // Check currencies
        // -----------------------------------------------------

        var currencies = await context.Currencies
            .AsNoTracking()
            .Where(x =>
                x.Id == dto.FromCurrencyId ||
                x.Id == dto.ToCurrencyId)
            .ToListAsync();

        if (currencies.Count != 2)
        {
            throw new InvalidOperationException(
                "دراوی سەرچاوە یان دراوی ئامانج نەدۆزرایەوە.");
        }

        // -----------------------------------------------------
        // Check currencies are active
        // -----------------------------------------------------

        if (currencies.Any(x => !x.IsActive))
        {
            throw new InvalidOperationException(
                "ناتوانرێت نرخی گۆڕینەوە بۆ دراوێکی ناچالاک تۆمار بکرێت.");
        }

        // -----------------------------------------------------
        // Check duplicate active pair
        // -----------------------------------------------------

        var exists = await context.ExchangeRates
            .AnyAsync(x =>
                !x.IsDeleted &&
                x.FromCurrencyId == dto.FromCurrencyId &&
                x.ToCurrencyId == dto.ToCurrencyId);

        if (exists)
        {
            throw new InvalidOperationException(
                "ئەم جفتەی دراوە پێشتر تۆمار کراوە. تکایە نرخی هەمان تۆمار نوێ بکەرەوە.");
        }

        // -----------------------------------------------------
        // Create
        // -----------------------------------------------------

        var exchangeRate = new ExchangeRate
        {
            Id = Guid.NewGuid(),

            FromCurrencyId = dto.FromCurrencyId,
            ToCurrencyId = dto.ToCurrencyId,

            Rate = dto.Rate
        };

        context.ExchangeRates.Add(exchangeRate);

        await context.SaveChangesAsync();

        // -----------------------------------------------------
        // Return created record
        // -----------------------------------------------------

        return await GetByIdAsync(exchangeRate.Id)
            ?? throw new InvalidOperationException(
                "نرخی گۆڕینەوە دروست کرا، بەڵام نەتوانرا دووبارە بخوێندرێتەوە.");
    }

    // =========================================================
    // Update
    // =========================================================


    public async Task UpdateAsync(UpdateExchangeRateDto dto)
    {
        if (dto.Id == Guid.Empty)
            throw new InvalidOperationException("ناسنامەی نرخی گۆڕینەوە دروست نییە.");

        if (dto.Rate <= 0)
            throw new InvalidOperationException("نرخی گۆڕینەوە دەبێت گەورەتر بێت لە سفر.");

        await using var context = await _contextFactory.CreateDbContextAsync();

        var exchangeRate = await context.ExchangeRates
            .FirstOrDefaultAsync(x => x.Id == dto.Id && !x.IsDeleted);

        if (exchangeRate is null)
            throw new InvalidOperationException("نرخی گۆڕینەوە نەدۆزرایەوە.");

        var oldRate = exchangeRate.Rate;

        // تەنها کاتێک History دروست دەکەین کە نرخەکە بەڕاستی گۆڕابێت.
        if (oldRate != dto.Rate)
        {
            var history = new ExchangeRateHistory
            {
                Id = Guid.NewGuid(),
                ExchangeRateId = exchangeRate.Id,
                FromCurrencyId = exchangeRate.FromCurrencyId,
                ToCurrencyId = exchangeRate.ToCurrencyId,
                OldRate = oldRate,
                NewRate = dto.Rate,
                Note = "گۆڕینی نرخی دراو"
            };

            context.ExchangeRateHistories.Add(history);

            exchangeRate.Rate = dto.Rate;
        }

        await context.SaveChangesAsync();
    }


    // =========================================================
    // Delete
    // =========================================================

    public async Task DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new InvalidOperationException(
                "ناسنامەی نرخی گۆڕینەوە دروست نییە.");
        }

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var exchangeRate = await context.ExchangeRates
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                !x.IsDeleted);

        if (exchangeRate is null)
        {
            throw new InvalidOperationException(
                "نرخی گۆڕینەوە نەدۆزرایەوە.");
        }

        // -----------------------------------------------------
        // Soft Delete
        //
        // ApplicationDbContext handles:
        // IsDeleted
        // DeletedAt
        // DeletedBy
        // UpdatedAt
        // UpdatedBy
        // -----------------------------------------------------

        context.ExchangeRates.Remove(exchangeRate);

        await context.SaveChangesAsync();
    }
}