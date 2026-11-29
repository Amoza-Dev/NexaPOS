
using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.CashBoxTransaction;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities.CashBoxEntities;
using NexaPOS.Domain.Enums;
using NexaPOS.Infrastructure.Persistence;

namespace NexaPOS.Infrastructure.Services;

public class CashBoxTransactionService : ICashBoxTransactionService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
    private readonly ICurrentBranchContext _currentBranchContext;

    public CashBoxTransactionService(
        IDbContextFactory<ApplicationDbContext> contextFactory,
        ICurrentBranchContext currentBranchContext)
    {
        _contextFactory = contextFactory;
        _currentBranchContext = currentBranchContext;
    }

    // GET ALL
    public async Task<List<CashBoxTransactionDto>> GetAllAsync()
    {
        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var query = context.CashBoxesTransactions
            .AsNoTracking()
            .Where(x =>
                !x.IsDeleted &&
                !x.CashBox.IsDeleted);

        var branchId = _currentBranchContext.BranchId;

        if (branchId.HasValue)
        {
            query = query.Where(x =>
                x.CashBox.BranchId == branchId.Value);
        }

        return await ProjectToDto(query, context)
            .OrderByDescending(x => x.TransactionDate)
            .ThenByDescending(x => x.Id)
            .ToListAsync();
    }

    // GET BY CASHBOX ID
    public async Task<List<CashBoxTransactionDto>>
        GetByCashBoxIdAsync(Guid cashBoxId)
    {
        if (cashBoxId == Guid.Empty)
        {
            throw new ArgumentException(
                "ناسنامەی خەزێنە نادروستە.",
                nameof(cashBoxId));
        }

        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var query = context.CashBoxesTransactions
            .AsNoTracking()
            .Where(x =>
                x.CashBoxId == cashBoxId &&
                !x.IsDeleted &&
                !x.CashBox.IsDeleted);

        var branchId = _currentBranchContext.BranchId;

        if (branchId.HasValue)
        {
            query = query.Where(x =>
                x.CashBox.BranchId == branchId.Value);
        }

        return await ProjectToDto(query, context)
            .OrderByDescending(x => x.TransactionDate)
            .ThenByDescending(x => x.Id)
            .ToListAsync();
    }

    // GET BY ID
    public async Task<CashBoxTransactionDto?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return null;

        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var query = context.CashBoxesTransactions
            .AsNoTracking()
            .Where(x =>
                x.Id == id &&
                !x.IsDeleted &&
                !x.CashBox.IsDeleted);

        var branchId = _currentBranchContext.BranchId;

        if (branchId.HasValue)
        {
            query = query.Where(x =>
                x.CashBox.BranchId == branchId.Value);
        }

        return await ProjectToDto(query, context)
            .FirstOrDefaultAsync();
    }

    // UPDATE
    public async Task<CashBoxTransactionDto?> UpdateAsync(
        UpdateCashBoxTransactionDto dto)
    {
        if (dto is null)
            throw new ArgumentNullException(nameof(dto));

        if (dto.Id == Guid.Empty)
        {
            throw new InvalidOperationException(
                "ناسنامەی مامەڵە نادروستە.");
        }

        if (dto.CashBoxId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "خەزێنە پێویستە.");
        }

        if (dto.Amount <= 0)
        {
            throw new InvalidOperationException(
                "بڕی مامەڵە دەبێت لە سفر زیاتر بێت.");
        }

        if (dto.TransactionDate == default)
        {
            throw new InvalidOperationException(
                "بەرواری مامەڵە پێویستە.");
        }

        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var branchId = _currentBranchContext.BranchId;

        var query = context.CashBoxesTransactions
            .Include(x => x.CashBox)
                .ThenInclude(x => x.Currency)
            .Where(x =>
                x.Id == dto.Id &&
                !x.IsDeleted &&
                !x.CashBox.IsDeleted);

        if (branchId.HasValue)
        {
            query = query.Where(x =>
                x.CashBox.BranchId == branchId.Value);
        }

        var transaction =
            await query.FirstOrDefaultAsync();

        if (transaction is null)
            return null;

        // OPENING BALANCE CANNOT BE UPDATED
        if (transaction.TransactionType ==
            CashBoxTransactionType.OpeningBalance)
        {
            throw new InvalidOperationException(
                "مامەڵەی بڕی سەرەتایی ناتوانرێت دەستکاری بکرێت.");
        }

        // TRANSFER TRANSACTIONS ARE MANAGED BY THE TRANSFER MODULE
        if (transaction.TransactionType is
            CashBoxTransactionType.TransferIn or
            CashBoxTransactionType.TransferOut)
        {
            throw new InvalidOperationException(
                "مامەڵەکانی گواستنەوە تەنها لە بەشی گواستنەوە دەستکاری دەکرێن.");
        }

        // GET TARGET CASHBOX
        var targetCashBox =
            await context.CashBoxes
                .Include(x => x.Currency)
                .FirstOrDefaultAsync(x =>
                    x.Id == dto.CashBoxId &&
                    !x.IsDeleted);

        if (targetCashBox is null)
        {
            throw new InvalidOperationException(
                "خەزێنەی نوێ نەدۆزرایەوە.");
        }

        if (!targetCashBox.IsActive)
        {
            throw new InvalidOperationException(
                "خەزێنەی نوێ چالاک نییە.");
        }

        // BRANCH VALIDATION
        if (targetCashBox.BranchId !=
            transaction.CashBox.BranchId)
        {
            throw new InvalidOperationException(
                "ناتوانیت مامەڵە بۆ خەزێنەی لقێکی تر بگوازیتەوە.");
        }

        // BASE CURRENCY VALIDATION
        if (targetCashBox.CurrencyId !=
            transaction.CashBox.CurrencyId)
        {
            throw new InvalidOperationException(
                "دراوی بنەڕەتی خەزێنەی نوێ دەبێت وەک دراوی خەزێنەی پێشوو بێت.");
        }

        // ORIGINAL CURRENCY VALIDATION
        if (dto.OriginalCurrencyId.HasValue)
        {
            if (dto.OriginalAmount is null ||
                dto.OriginalAmount <= 0 ||
                dto.ExchangeRate is null ||
                dto.ExchangeRate <= 0)
            {
                throw new InvalidOperationException(
                    "بڕی دراوی سەرەکی و نرخی گۆڕین پێویستن.");
            }

            if (dto.OriginalCurrencyId.Value ==
                targetCashBox.CurrencyId)
            {
                throw new InvalidOperationException(
                    "ئەگەر دراوی مامەڵە هەمان دراوی بنەڕەتی خەزێنە بێت، پێویست بە زانیاری دراوی سەرەکی نییە.");
            }

            var originalCurrencyExists =
                await context.Currencies.AnyAsync(x =>
                    x.Id == dto.OriginalCurrencyId.Value &&
                    !x.IsDeleted);

            if (!originalCurrencyExists)
            {
                throw new InvalidOperationException(
                    "دراوی سەرەکی نەدۆزرایەوە.");
            }
        }
        else if (dto.OriginalAmount.HasValue ||
                 dto.ExchangeRate.HasValue)
        {
            throw new InvalidOperationException(
                "بۆ دانانی بڕی دراوی سەرەکی و نرخی گۆڕین، دراوی سەرەکی دیاری بکە.");
        }

        // UPDATE TRANSACTION
        transaction.CashBoxId = dto.CashBoxId;
        transaction.Amount = dto.Amount;

        transaction.OriginalAmount =
            dto.OriginalAmount;

        transaction.OriginalCurrencyId =
            dto.OriginalCurrencyId;

        transaction.ExchangeRate =
            dto.ExchangeRate;

        transaction.TransactionDate =
            dto.TransactionDate;

        transaction.Description =
            dto.Description?.Trim();

        transaction.Note =
            dto.Note?.Trim();

        transaction.InvoiceNumber =
            dto.InvoiceNumber?.Trim();

        await context.SaveChangesAsync();

        return await GetByIdAsync(transaction.Id);
    }

    // PROJECT TO DTO
    private static IQueryable<CashBoxTransactionDto> ProjectToDto(
        IQueryable<CashBoxTransaction> query,
        ApplicationDbContext context)
    {
        return query.Select(x =>
            new CashBoxTransactionDto
            {
                Id = x.Id,

                CashBoxId = x.CashBoxId,
                CashBoxName = x.CashBox.Name,

                TransactionType = x.TransactionType,
                TransactionNumber = x.TransactionNumber,

                Amount = x.Amount,

                OriginalAmount = x.OriginalAmount,
                OriginalCurrencyId = x.OriginalCurrencyId,

                OriginalCurrencyCode =
                    x.OriginalCurrency != null
                        ? x.OriginalCurrency.Code
                        : null,

                ExchangeRate = x.ExchangeRate,
                TransactionDate = x.TransactionDate,

                Description = x.Description,
                Note = x.Note,

                InvoiceNumber = x.InvoiceNumber,

                CreatedAt = x.CreatedAt,

                CreatedBy = context.Users
                    .Where(u =>
                        x.CreatedBy != null &&
                        u.Id.ToString() == x.CreatedBy)
                    .Select(u => u.UserName)
                    .FirstOrDefault()
            });
    }
}
