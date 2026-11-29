
using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.ExchangeRate;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities;
using NexaPOS.Infrastructure.Persistence;

namespace NexaPOS.Infrastructure.Services;

public class ExchangeRateHistoryService
    : IExchangeRateHistoryService
{
    private readonly IDbContextFactory<ApplicationDbContext>
        _contextFactory;

    public ExchangeRateHistoryService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    // =========================================================
    // GET ALL
    // =========================================================

    public async Task<List<ExchangeRateHistoryDto>> GetAllAsync()
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.ExchangeRateHistories
            .AsNoTracking()
            .Where(h => !h.IsDeleted)
            .OrderByDescending(h => h.CreatedAt)
            .Select(h => new ExchangeRateHistoryDto
            {
                Id = h.Id,

                ExchangeRateId = h.ExchangeRateId,

                FromCurrencyCode = context.Currencies
                    .Where(c => c.Id == h.FromCurrencyId)
                    .Select(c => c.Code)
                    .FirstOrDefault() ?? string.Empty,

                ToCurrencyCode = context.Currencies
                    .Where(c => c.Id == h.ToCurrencyId)
                    .Select(c => c.Code)
                    .FirstOrDefault() ?? string.Empty,

                OldRate = h.OldRate,

                NewRate = h.NewRate,

                ChangedAt = h.CreatedAt,

                UserName = context.Users
                    .Where(u =>
                        h.CreatedBy != null &&
                        u.Id.ToString() == h.CreatedBy)
                    .Select(u => u.UserName)
                    .FirstOrDefault(),

                Note = h.Note
            })
            .ToListAsync();
    }

    // =========================================================
    // GET BY EXCHANGE RATE ID
    // =========================================================

    public async Task<List<ExchangeRateHistoryDto>>
        GetByExchangeRateIdAsync(Guid exchangeRateId)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.ExchangeRateHistories
            .AsNoTracking()
            .Where(h =>
                h.ExchangeRateId == exchangeRateId &&
                !h.IsDeleted)
            .OrderByDescending(h => h.CreatedAt)
            .Select(h => new ExchangeRateHistoryDto
            {
                Id = h.Id,

                ExchangeRateId = h.ExchangeRateId,

                FromCurrencyCode = context.Currencies
                    .Where(c => c.Id == h.FromCurrencyId)
                    .Select(c => c.Code)
                    .FirstOrDefault() ?? string.Empty,

                ToCurrencyCode = context.Currencies
                    .Where(c => c.Id == h.ToCurrencyId)
                    .Select(c => c.Code)
                    .FirstOrDefault() ?? string.Empty,

                OldRate = h.OldRate,

                NewRate = h.NewRate,

                ChangedAt = h.CreatedAt,

                UserName = context.Users
                    .Where(u =>
                        h.CreatedBy != null &&
                        u.Id.ToString() == h.CreatedBy)
                    .Select(u => u.UserName)
                    .FirstOrDefault(),

                Note = h.Note
            })
            .ToListAsync();
    }

    // =========================================================
    // ADD HISTORY
    // =========================================================

    public async Task AddAsync(
        CreateExchangeRateHistoryDto dto)
    {
        if (dto.ExchangeRateId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "ناسنامەی نرخی گۆڕینەوە دروست نییە.");
        }

        // OldRate can be zero for the initial history record.
        if (dto.OldRate < 0)
        {
            throw new InvalidOperationException(
                "نرخی کۆن نابێت لە سفر کەمتر بێت.");
        }

        if (dto.NewRate <= 0)
        {
            throw new InvalidOperationException(
                "نرخی نوێ دەبێت گەورەتر بێت لە سفر.");
        }

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        // -----------------------------------------------------
        // Get Exchange Rate
        // -----------------------------------------------------

        var exchangeRate = await context.ExchangeRates
            .AsNoTracking()
            .Where(x =>
                x.Id == dto.ExchangeRateId &&
                !x.IsDeleted)
            .Select(x => new
            {
                x.Id,
                x.FromCurrencyId,
                x.ToCurrencyId
            })
            .FirstOrDefaultAsync();

        if (exchangeRate == null)
        {
            throw new KeyNotFoundException(
                "نرخی گۆڕینەوە نەدۆزرایەوە.");
        }

        // -----------------------------------------------------
        // Create History
        // -----------------------------------------------------

        var history = new ExchangeRateHistory
        {
            ExchangeRateId = exchangeRate.Id,

            FromCurrencyId = exchangeRate.FromCurrencyId,

            ToCurrencyId = exchangeRate.ToCurrencyId,

            OldRate = dto.OldRate,

            NewRate = dto.NewRate,

            Note = dto.Note
        };

        context.ExchangeRateHistories.Add(history);

        // -----------------------------------------------------
        // Save
        // -----------------------------------------------------

        await context.SaveChangesAsync();
    }
}
