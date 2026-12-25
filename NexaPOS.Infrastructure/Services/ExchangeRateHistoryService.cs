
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

    // =====================================================
    // GET ALL
    // =====================================================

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
                CurrencyCode = h.ExchangeRate.Currency.Code,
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

    // =====================================================
    // GET BY EXCHANGE RATE ID
    // =====================================================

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
                CurrencyCode = h.ExchangeRate.Currency.Code,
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

    // =====================================================
    // ADD HISTORY
    // =====================================================

    public async Task AddAsync(
        CreateExchangeRateHistoryDto dto)
    {
        if (dto.ExchangeRateId == Guid.Empty)
            throw new InvalidOperationException(
                "ناسنامەی نرخی گۆڕینەوە دروست نییە.");

        if (dto.OldRate <= 0)
            throw new InvalidOperationException(
                "نرخی کۆن دەبێت گەورەتر بێت لە سفر.");

        if (dto.NewRate <= 0)
            throw new InvalidOperationException(
                "نرخی نوێ دەبێت گەورەتر بێت لە سفر.");

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var exchangeRate = await context.ExchangeRates
            .Include(x => x.Currency)
            .FirstOrDefaultAsync(x =>
                x.Id == dto.ExchangeRateId &&
                !x.IsDeleted);

        if (exchangeRate == null)
            throw new KeyNotFoundException(
                "نرخی گۆڕینەوە نەدۆزرایەوە.");

        if (exchangeRate.Currency.IsBaseCurrency)
            throw new InvalidOperationException(
                "دراوی بنەڕەت نرخی ئاڵوگۆڕی نییە.");

        var history = new ExchangeRateHistory
        {
            Id = Guid.NewGuid(),
            ExchangeRateId = dto.ExchangeRateId,
            OldRate = dto.OldRate,
            NewRate = dto.NewRate,
            Note = string.IsNullOrWhiteSpace(dto.Note)
                ? null
                : dto.Note.Trim()
        };

        context.ExchangeRateHistories.Add(history);

        await context.SaveChangesAsync();
    }
}
