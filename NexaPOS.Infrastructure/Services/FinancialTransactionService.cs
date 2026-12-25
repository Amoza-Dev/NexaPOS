
using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.FinancialTransaction;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities;
using NexaPOS.Domain.Enums;
using NexaPOS.Infrastructure.Persistence;

namespace NexaPOS.Infrastructure.Services;

public class FinancialTransactionService : IFinancialTransactionService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public FinancialTransactionService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    // =========================================================
    // GET ALL
    // =========================================================

    public async Task<List<FinancialTransactionDto>> GetAllAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.FinancialTransactions
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.Date)
            .Select(x => new FinancialTransactionDto
            {
                Id = x.Id,
                AccountId = x.AccountId,
                AccountName = x.Account != null
                    ? x.Account.Name
                    : string.Empty,

                OriginalCurrencyId = x.OriginalCurrencyId,
                OriginalCurrencyCode = x.OriginalCurrency != null
                    ? x.OriginalCurrency.Code
                    : string.Empty,

                OriginalAmount = x.OriginalAmount,
                Amount = x.Amount,
                ExchangeRate = x.ExchangeRate,

                Type = x.Type,
                ReferenceNumber = x.ReferenceNumber,
                Description = x.Description,
                ReferenceId = x.ReferenceId,
                Date = x.Date,

                CreatedBy = context.Users
                    .Where(u => x.CreatedBy != null &&
                                u.Id.ToString() == x.CreatedBy)
                    .Select(u => u.UserName)
                    .FirstOrDefault()
            })
            .ToListAsync();
    }

    // =========================================================
    // GET BY ACCOUNT ID
    // =========================================================

    public async Task<List<FinancialTransactionDto>> GetByAccountIdAsync(
        Guid accountId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.FinancialTransactions
            .AsNoTracking()
            .Where(x => x.AccountId == accountId && !x.IsDeleted)
            .OrderByDescending(x => x.Date)
            .Select(x => new FinancialTransactionDto
            {
                Id = x.Id,
                AccountId = x.AccountId,
                AccountName = x.Account != null
                    ? x.Account.Name
                    : string.Empty,

                OriginalCurrencyId = x.OriginalCurrencyId,
                OriginalCurrencyCode = x.OriginalCurrency != null
                    ? x.OriginalCurrency.Code
                    : string.Empty,

                OriginalAmount = x.OriginalAmount,
                Amount = x.Amount,
                ExchangeRate = x.ExchangeRate,

                Type = x.Type,
                ReferenceNumber = x.ReferenceNumber,
                Description = x.Description,
                ReferenceId = x.ReferenceId,
                Date = x.Date,

                CreatedBy = context.Users
                    .Where(u => x.CreatedBy != null &&
                                u.Id.ToString() == x.CreatedBy)
                    .Select(u => u.UserName)
                    .FirstOrDefault()
            })
            .ToListAsync();
    }

    // =========================================================
    // GET BY ID
    // =========================================================

    public async Task<FinancialTransactionDto?> GetByIdAsync(Guid id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.FinancialTransactions
            .AsNoTracking()
            .Where(x => x.Id == id && !x.IsDeleted)
            .Select(x => new FinancialTransactionDto
            {
                Id = x.Id,
                AccountId = x.AccountId,
                AccountName = x.Account != null
                    ? x.Account.Name
                    : string.Empty,

                OriginalCurrencyId = x.OriginalCurrencyId,
                OriginalCurrencyCode = x.OriginalCurrency != null
                    ? x.OriginalCurrency.Code
                    : string.Empty,

                OriginalAmount = x.OriginalAmount,
                Amount = x.Amount,
                ExchangeRate = x.ExchangeRate,

                Type = x.Type,
                ReferenceNumber = x.ReferenceNumber,
                Description = x.Description,
                ReferenceId = x.ReferenceId,
                Date = x.Date,

                CreatedBy = context.Users
                    .Where(u => x.CreatedBy != null &&
                                u.Id.ToString() == x.CreatedBy)
                    .Select(u => u.UserName)
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync();
    }

    // =========================================================
    // CREATE
    // =========================================================

    public async Task<FinancialTransactionDto> CreateAsync(
        CreateFinancialTransactionDto dto)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        if (dto.OriginalAmount <= 0)
            throw new InvalidOperationException(
                "بڕی تراکنش دەبێت لە سفر زیاتر بێت.");

        if (dto.Type == FinancialTransactionType.OpeningBalance ||
            dto.Type == FinancialTransactionType.OpeningBalanceCredit)
        {
            throw new InvalidOperationException(
                "بڕی سەرەتایی تەنها لە کاتی دروستکردنی حیساب تۆمار دەکرێت.");
        }

        var account = await context.Accounts
            .Include(x => x.Currency)
            .FirstOrDefaultAsync(x =>
                x.Id == dto.AccountId &&
                !x.IsDeleted);

        if (account is null)
            throw new InvalidOperationException(
                "حیساب نەدۆزرایەوە.");

        if (account.Currency is null ||
            !account.Currency.IsActive)
        {
            throw new InvalidOperationException(
                "دراوی سەرەکی حیساب چالاک نییە.");
        }

        var originalCurrency = await context.Currencies
            .FirstOrDefaultAsync(x =>
                x.Id == dto.OriginalCurrencyId &&
                !x.IsDeleted &&
                x.IsActive);

        if (originalCurrency is null)
            throw new InvalidOperationException(
                "دراوی تراکنش نەدۆزرایەوە یان چالاک نییە.");

        decimal exchangeRate;

        if (account.CurrencyId == dto.OriginalCurrencyId)
        {
            exchangeRate = 1m;
        }
        else
        {
            if (dto.ExchangeRate <= 0)
                throw new InvalidOperationException(
                    "نرخی گۆڕینەوە دەبێت لە سفر زیاتر بێت.");

            exchangeRate = dto.ExchangeRate;
        }

        var convertedAmount = CalculateConvertedAmount(
            dto.OriginalAmount,
            exchangeRate,
            account.Currency.DecimalPlaces);

        var transaction = new FinancialTransaction
        {
            Id = Guid.NewGuid(),

            AccountId = account.Id,

            OriginalCurrencyId = originalCurrency.Id,
            OriginalAmount = dto.OriginalAmount,

            ExchangeRate = exchangeRate,
            Amount = convertedAmount,

            Type = dto.Type,
            ReferenceNumber = dto.ReferenceNumber?.Trim(),
            Description = dto.Description?.Trim(),
            ReferenceId = dto.ReferenceId,
            Date = dto.Date
        };

        context.FinancialTransactions.Add(transaction);

        await context.SaveChangesAsync();

        return (await GetByIdAsync(transaction.Id))!;
    }

    // =========================================================
    // UPDATE
    // =========================================================

    public async Task<FinancialTransactionDto?> UpdateAsync(
        UpdateFinancialTransactionDto dto)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var transaction = await context.FinancialTransactions
            .Include(x => x.Account)
                .ThenInclude(x => x!.Currency)
            .FirstOrDefaultAsync(x =>
                x.Id == dto.Id &&
                !x.IsDeleted);

        if (transaction is null)
            return null;

        if (IsOpeningBalance(transaction.Type))
        {
            throw new InvalidOperationException(
                "مامەڵەی بڕی سەرەتایی ناتوانرێت بە شێوەی ئاسایی دەستکاری بکرێت.");
        }

        if (dto.OriginalAmount <= 0)
            throw new InvalidOperationException(
                "بڕی تراکنش دەبێت لە سفر زیاتر بێت.");

        if (transaction.Account?.Currency is null)
            throw new InvalidOperationException(
                "دراوی سەرەکی حیساب نەدۆزرایەوە.");

        transaction.OriginalAmount = dto.OriginalAmount;

        transaction.Amount = CalculateConvertedAmount(
            transaction.OriginalAmount,
            transaction.ExchangeRate,
            transaction.Account.Currency.DecimalPlaces);

        transaction.Type = dto.Type;
        transaction.ReferenceNumber = dto.ReferenceNumber?.Trim();
        transaction.Description = dto.Description?.Trim();
        transaction.Date = dto.Date;

        await context.SaveChangesAsync();

        return await GetByIdAsync(transaction.Id);
    }

    // =========================================================
    // REVERSE
    // =========================================================

    public async Task<bool> ReverseAsync(Guid id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        await using var dbTransaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            var original = await context.FinancialTransactions
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    !x.IsDeleted);

            if (original is null)
                return false;

            if (IsOpeningBalance(original.Type))
            {
                throw new InvalidOperationException(
                    "مامەڵەی بڕی سەرەتایی بە Reverse ـی ئاسایی ناتوانرێت هەڵبوەشێنرێتەوە.");
            }

            var alreadyReversed = await context.FinancialTransactions
                .AnyAsync(x =>
                    x.ReferenceId == original.Id &&
                    (x.Type == FinancialTransactionType.Adjustment ||
                     x.Type == FinancialTransactionType.AdjustmentOutgoing) &&
                    !x.IsDeleted);

            if (alreadyReversed)
            {
                throw new InvalidOperationException(
                    "ئەم مامەڵەیە پێشتر هەڵوەشێنراوەتەوە.");
            }

            var reverseType = IsIncoming(original.Type)
                ? FinancialTransactionType.AdjustmentOutgoing
                : FinancialTransactionType.Adjustment;

            var reverseTransaction = new FinancialTransaction
            {
                Id = Guid.NewGuid(),

                AccountId = original.AccountId,

                OriginalCurrencyId = original.OriginalCurrencyId,
                OriginalAmount = original.OriginalAmount,

                Amount = original.Amount,
                ExchangeRate = original.ExchangeRate,

                Type = reverseType,

                ReferenceNumber =
                    $"REV-{original.ReferenceNumber ?? original.Id.ToString("N")[..8]}",

                Description =
                    $"هەڵوەشاندنەوەی مامەڵەی {original.ReferenceNumber ?? original.Id.ToString()}",

                ReferenceId = original.Id,
                Date = DateTime.UtcNow
            };

            context.FinancialTransactions.Add(reverseTransaction);

            await context.SaveChangesAsync();

            await dbTransaction.CommitAsync();

            return true;
        }
        catch
        {
            await dbTransaction.RollbackAsync();
            throw;
        }
    }

    // =========================================================
    // HELPERS
    // =========================================================

    private static decimal CalculateConvertedAmount(
        decimal originalAmount,
        decimal exchangeRate,
        int decimalPlaces)
    {
        if (originalAmount < 0)
            throw new InvalidOperationException(
                "بڕی تراکنش نابێت نەرێنی بێت.");

        if (exchangeRate <= 0)
            throw new InvalidOperationException(
                "نرخی گۆڕینەوە دەبێت لە سفر زیاتر بێت.");

        return Math.Round(
            originalAmount * exchangeRate,
            decimalPlaces,
            MidpointRounding.AwayFromZero);
    }

    private static bool IsOpeningBalance(
        FinancialTransactionType type)
    {
        return type == FinancialTransactionType.OpeningBalance ||
               type == FinancialTransactionType.OpeningBalanceCredit;
    }

    private static bool IsIncoming(FinancialTransactionType type)
    {
        return type switch
        {
            FinancialTransactionType.Purchase => true,
            FinancialTransactionType.PurchaseDiscount => false,

            FinancialTransactionType.Sale => false,
            FinancialTransactionType.SaleDiscount => true,

            FinancialTransactionType.Payment => false,
            FinancialTransactionType.PaymentDiscount => true,

            FinancialTransactionType.Receipt => true,
            FinancialTransactionType.ReceiptDiscount => false,

            FinancialTransactionType.Return => true,

            FinancialTransactionType.DamageAdjustment => false,

            FinancialTransactionType.Adjustment => true,
            FinancialTransactionType.AdjustmentOutgoing => false,

            FinancialTransactionType.Other => true,

            FinancialTransactionType.OpeningBalance => true,
            FinancialTransactionType.OpeningBalanceCredit => false,

            _ => false
        };
    }
}
