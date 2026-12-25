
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

    // =====================================================
    // GET ALL
    // =====================================================

    public async Task<IEnumerable<ExchangeRateDto>> GetAllAsync()
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.ExchangeRates
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.Currency.Code)
            .Select(x => new ExchangeRateDto
            {
                Id = x.Id,
                CurrencyId = x.CurrencyId,
                CurrencyName = x.Currency.Name,
                CurrencyCode = x.Currency.Code,
                Rate = x.Rate,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();
    }

    // =====================================================
    // GET BY ID
    // =====================================================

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
                CurrencyId = x.CurrencyId,
                CurrencyName = x.Currency.Name,
                CurrencyCode = x.Currency.Code,
                Rate = x.Rate,
                CreatedAt = x.CreatedAt
            })
            .FirstOrDefaultAsync();
    }

    // =====================================================
    // CREATE
    // =====================================================

    public async Task<ExchangeRateDto> CreateAsync(
        CreateExchangeRateDto dto)
    {
        if (dto.CurrencyId == Guid.Empty)
            throw new InvalidOperationException(
                "دراوێکی دروست هەڵبژێرە.");

        if (dto.Rate <= 0)
            throw new InvalidOperationException(
                "نرخی گۆڕینەوە دەبێت گەورەتر بێت لە سفر.");

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var currency = await context.Currencies
            .FirstOrDefaultAsync(x =>
                x.Id == dto.CurrencyId &&
                !x.IsDeleted &&
                x.IsActive);

        if (currency is null)
            throw new InvalidOperationException(
                "دراوەکە نەدۆزرایەوە یان چالاک نییە.");

        if (currency.IsBaseCurrency)
            throw new InvalidOperationException(
                "نرخی دراوی بنەڕەت هەمیشە 1 ـە و پێویست ناکات تۆماری بۆ دروست بکرێت.");

        var exists = await context.ExchangeRates
            .AnyAsync(x =>
                x.CurrencyId == dto.CurrencyId &&
                !x.IsDeleted);

        if (exists)
            throw new InvalidOperationException(
                "نرخی ئەم دراوە پێشتر تۆمار کراوە.");

        var exchangeRate = new ExchangeRate
        {
            Id = Guid.NewGuid(),
            CurrencyId = dto.CurrencyId,
            Rate = dto.Rate
        };

        context.ExchangeRates.Add(exchangeRate);

        await context.SaveChangesAsync();

        return await GetByIdAsync(exchangeRate.Id)
            ?? throw new InvalidOperationException(
                "نرخی گۆڕینەوە دروست کرا، بەڵام نەتوانرا دووبارە بخوێندرێتەوە.");
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public async Task UpdateAsync(UpdateExchangeRateDto dto)
    {
        if (dto.Id == Guid.Empty)
            throw new InvalidOperationException(
                "ناسنامەی نرخی گۆڕینەوە دروست نییە.");

        if (dto.Rate <= 0)
            throw new InvalidOperationException(
                "نرخی گۆڕینەوە دەبێت گەورەتر بێت لە سفر.");

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        var exchangeRate = await context.ExchangeRates
            .Include(x => x.Currency)
            .FirstOrDefaultAsync(x =>
                x.Id == dto.Id &&
                !x.IsDeleted);

        if (exchangeRate is null)
            throw new InvalidOperationException(
                "نرخی گۆڕینەوە نەدۆزرایەوە.");

        if (exchangeRate.Currency.IsBaseCurrency)
            throw new InvalidOperationException(
                "نرخی دراوی بنەڕەت ناتوانرێت بگۆڕدرێت.");

        var oldRate = exchangeRate.Rate;

        if (oldRate != dto.Rate)
        {
            var history = new ExchangeRateHistory
            {
                Id = Guid.NewGuid(),
                ExchangeRateId = exchangeRate.Id,
                OldRate = oldRate,
                NewRate = dto.Rate,
                Note = "گۆڕینی نرخی دراو"
            };

            context.ExchangeRateHistories.Add(history);

            exchangeRate.Rate = dto.Rate;

            await context.SaveChangesAsync();
        }

        await transaction.CommitAsync();
    }

    // =====================================================
    // DELETE
    // =====================================================

    public async Task DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            throw new InvalidOperationException(
                "ناسنامەی نرخی گۆڕینەوە دروست نییە.");

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var exchangeRate = await context.ExchangeRates
            .Include(x => x.Currency)
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                !x.IsDeleted);

        if (exchangeRate is null)
            throw new InvalidOperationException(
                "نرخی گۆڕینەوە نەدۆزرایەوە.");

        if (exchangeRate.Currency.IsBaseCurrency)
            throw new InvalidOperationException(
                "نرخی دراوی بنەڕەت ناتوانرێت بسڕدرێتەوە.");

        context.ExchangeRates.Remove(exchangeRate);

        await context.SaveChangesAsync();
    }
}
