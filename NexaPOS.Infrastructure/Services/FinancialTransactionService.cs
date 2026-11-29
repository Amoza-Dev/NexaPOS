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
                AccountName = x.Account != null ? x.Account.Name : string.Empty,
                CurrencyId = x.CurrencyId,
                CurrencyCode = x.Currency != null ? x.Currency.Code : string.Empty,
                Amount = x.Amount,
                ExchangeRate = x.ExchangeRate,
                Type = x.Type,
                ReferenceNumber = x.ReferenceNumber,
                Description = x.Description,
                ReferenceId = x.ReferenceId,
                Date = x.Date,
                CreatedBy = context.Users
                    .Where(u => x.CreatedBy != null && u.Id.ToString() == x.CreatedBy)
                    .Select(u => u.UserName)
                    .FirstOrDefault()
            })
            .ToListAsync();
    }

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
                AccountName = x.Account != null ? x.Account.Name : string.Empty,
                CurrencyId = x.CurrencyId,
                CurrencyCode = x.Currency != null ? x.Currency.Code : string.Empty,
                Amount = x.Amount,
                ExchangeRate = x.ExchangeRate,
                Type = x.Type,
                ReferenceNumber = x.ReferenceNumber,
                Description = x.Description,
                ReferenceId = x.ReferenceId,
                Date = x.Date,
                CreatedBy = context.Users
                    .Where(u => x.CreatedBy != null && u.Id.ToString() == x.CreatedBy)
                    .Select(u => u.UserName)
                    .FirstOrDefault()
            })
            .ToListAsync();
    }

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
                AccountName = x.Account != null ? x.Account.Name : string.Empty,
                CurrencyId = x.CurrencyId,
                CurrencyCode = x.Currency != null ? x.Currency.Code : string.Empty,
                Amount = x.Amount,
                ExchangeRate = x.ExchangeRate,
                Type = x.Type,
                ReferenceNumber = x.ReferenceNumber,
                Description = x.Description,
                ReferenceId = x.ReferenceId,
                Date = x.Date,
                CreatedBy = context.Users
                    .Where(u => x.CreatedBy != null && u.Id.ToString() == x.CreatedBy)
                    .Select(u => u.UserName)
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<FinancialTransactionDto> CreateAsync(
        CreateFinancialTransactionDto dto)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var accountExists = await context.Accounts
            .AnyAsync(x => x.Id == dto.AccountId && !x.IsDeleted);

        if (!accountExists)
            throw new InvalidOperationException(
                "حیساب نەدۆزرایەوە.");

        var currencyExists = await context.Currencies
            .AnyAsync(x => x.Id == dto.CurrencyId && !x.IsDeleted);

        if (!currencyExists)
            throw new InvalidOperationException(
                "دراو نەدۆزرایەوە.");

        var transaction = new FinancialTransaction
        {
            Id = Guid.NewGuid(),
            AccountId = dto.AccountId,
            CurrencyId = dto.CurrencyId,
            Amount = dto.Amount,
            ExchangeRate = dto.ExchangeRate,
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

    public async Task<FinancialTransactionDto?> UpdateAsync(
        UpdateFinancialTransactionDto dto)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var transaction = await context.FinancialTransactions
            .FirstOrDefaultAsync(x => x.Id == dto.Id && !x.IsDeleted);

        if (transaction is null)
            return null;

        if (transaction.Type == FinancialTransactionType.OpeningBalance)
        {
            throw new InvalidOperationException(
                "مامەڵەی بڕی سەرەتایی ناتوانرێت بە شێوەی ئاسایی دەستکاری بکرێت.");
        }

        transaction.Amount = dto.Amount;
        transaction.Type = dto.Type;
        transaction.ReferenceNumber = dto.ReferenceNumber?.Trim();
        transaction.Description = dto.Description?.Trim();
        transaction.Date = dto.Date;

        await context.SaveChangesAsync();

        return await GetByIdAsync(transaction.Id);
    }

    public async Task<bool> ReverseAsync(Guid id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        await using var dbTransaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            var original = await context.FinancialTransactions
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (original is null)
                return false;

            if (original.Type == FinancialTransactionType.OpeningBalance)
            {
                throw new InvalidOperationException(
                    "مامەڵەی بڕی سەرەتایی بە Reverse ـی ئاسایی ناتوانرێت هەڵبوەشێنرێتەوە.");
            }

            var alreadyReversed = await context.FinancialTransactions
                .AnyAsync(x =>
                    x.ReferenceId == original.Id &&
                    x.Type == FinancialTransactionType.Adjustment &&
                    !x.IsDeleted);

            if (alreadyReversed)
            {
                throw new InvalidOperationException(
                    "ئەم مامەڵەیە پێشتر هەڵوەشێنراوەتەوە.");
            }

            var reverseType = IsIncoming(original.Type)
                ? FinancialTransactionType.Adjustment
                : FinancialTransactionType.Adjustment;

            var reverseTransaction = new FinancialTransaction
            {
                Id = Guid.NewGuid(),
                AccountId = original.AccountId,
                CurrencyId = original.CurrencyId,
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

            FinancialTransactionType.Other => true,

            FinancialTransactionType.OpeningBalance => true,

            _ => false
        };
    }
}