
using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.CashBoxOutIn;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities;
using NexaPOS.Domain.Entities.CashBoxEntities;
using NexaPOS.Domain.Enums;
using NexaPOS.Infrastructure.Persistence;

namespace NexaPOS.Infrastructure.Services;

public class CashBoxOutInService : ICashBoxOutInService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
    private readonly IUserBranchService _userBranchService;
    private readonly ICurrentBranchContext _currentBranchContext;
    private readonly INumberingService _numberingService;

    public CashBoxOutInService(
        IDbContextFactory<ApplicationDbContext> contextFactory,
        IUserBranchService userBranchService,
        ICurrentBranchContext currentBranchContext,
        INumberingService numberingService)
    {
        _contextFactory = contextFactory;
        _userBranchService = userBranchService;
        _currentBranchContext = currentBranchContext;
        _numberingService = numberingService;
    }

    // =========================================================
    // GET ALL
    // =========================================================

    public async Task<List<CashBoxOutInDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var query = context.CashBoxesOutIn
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

        return await query
            .OrderByDescending(x => x.TransactionDate)
            .ThenByDescending(x => x.CreatedAt)
            .Select(x => new CashBoxOutInDto
            {
                Id = x.Id,
                CashBoxId = x.CashBoxId,
                CashBoxName = x.CashBox.Name,
                Type = x.Type,
                TransactionNumber = x.TransactionNumber,
                Amount = x.Amount,
                TransactionDate = x.TransactionDate,
                Note = x.Note,
                CreatedAt = x.CreatedAt,
                CreatedByName = context.Users
                    .Where(u =>
                        x.CreatedBy != null &&
                        u.Id.ToString() == x.CreatedBy)
                    .Select(u => u.UserName)
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);
    }

    // =========================================================
    // GET BY ID
    // =========================================================

    public async Task<CashBoxOutInDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            return null;

        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var query = context.CashBoxesOutIn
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

        return await query
            .Select(x => new CashBoxOutInDto
            {
                Id = x.Id,
                CashBoxId = x.CashBoxId,
                CashBoxName = x.CashBox.Name,
                Type = x.Type,
                TransactionNumber = x.TransactionNumber,
                Amount = x.Amount,
                TransactionDate = x.TransactionDate,
                Note = x.Note,
                CreatedAt = x.CreatedAt,
                CreatedByName = context.Users
                    .Where(u =>
                        x.CreatedBy != null &&
                        u.Id.ToString() == x.CreatedBy)
                    .Select(u => u.UserName)
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    // =========================================================
    // CREATE
    // =========================================================

    public async Task<CashBoxOutInDto> CreateAsync(
        CreateCashBoxOutInDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        ValidateTransaction(
            dto.CashBoxId,
            dto.Type,
            dto.Amount,
            dto.TransactionDate);

        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var branchId = _currentBranchContext.BranchId;

        var cashBoxQuery = context.CashBoxes
            .Include(x => x.Currency)
            .Where(x =>
                x.Id == dto.CashBoxId &&
                !x.IsDeleted);

        if (branchId.HasValue)
        {
            cashBoxQuery = cashBoxQuery.Where(x =>
                x.BranchId == branchId.Value);
        }

        var cashBox = await cashBoxQuery
            .FirstOrDefaultAsync(cancellationToken);

        if (cashBox is null)
        {
            throw new InvalidOperationException(
                "خەزێنەکە نەدۆزرایەوە یان دەستگەیشتنت پێی نییە.");
        }

        if (!cashBox.IsActive)
        {
            throw new InvalidOperationException(
                "خەزێنەکە چالاک نییە.");
        }

        // GENERATE TRANSACTION NUMBER

        // GENERATE TRANSACTION NUMBER

        var invoiceNumber =
            await _numberingService.GetNextCodeAsync(
                cashBox.BranchId,
                dto.Type == CashBoxTransactionType.CashIn
                    ? NumberingType.CashBoxIn
                    : NumberingType.CashBoxOut,
                cancellationToken);

        var transactionNumber =
            await _numberingService.GetNextCodeAsync(
                cashBox.BranchId,
                NumberingType.CashBoxTransaction,
                cancellationToken);

        // CREATE CASHBOX OUT IN

        var outIn = new CashBoxOutIn
        {
            Id = Guid.NewGuid(),
            CashBoxId = cashBox.Id,
            Type = dto.Type,
            TransactionNumber = invoiceNumber,
            Amount = dto.Amount,
            TransactionDate = dto.TransactionDate,
            Note = dto.Note?.Trim()
        };

        // CREATE MATCHING CASHBOX TRANSACTION

        var cashBoxTransaction = new CashBoxTransaction
        {
            Id = Guid.NewGuid(),
            CashBoxId = cashBox.Id,
            TransactionType = dto.Type,
            TransactionNumber = transactionNumber,
            InvoiceNumber = invoiceNumber,
            Amount = dto.Amount,
            TransactionDate =
                dto.TransactionDate.ToDateTime(TimeOnly.MinValue),
            Description = dto.Type == CashBoxTransactionType.CashIn
                ? "پارەدانەوە بۆ خەزێنە"
                : "پارەدەرهێنان لە خەزێنە",
            Note = dto.Note?.Trim()
        };

        // SAVE BOTH ATOMICALLY

        await using var dbTransaction =
            await context.Database.BeginTransactionAsync(
                cancellationToken);

        try
        {
            context.CashBoxesOutIn.Add(outIn);
            context.CashBoxesTransactions.Add(cashBoxTransaction);

            await context.SaveChangesAsync(cancellationToken);

            await dbTransaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await dbTransaction.RollbackAsync(cancellationToken);
            throw;
        }

        outIn.CashBox = cashBox;

        return MapToDto(outIn);
    }

    // =========================================================
    // UPDATE
    // =========================================================

    public async Task<CashBoxOutInDto> UpdateAsync(
        UpdateCashBoxOutInDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (dto.Id == Guid.Empty)
        {
            throw new InvalidOperationException(
                "ناسنامەی مامەڵە نادروستە.");
        }

        ValidateTransaction(
            dto.CashBoxId,
            dto.Type,
            dto.Amount,
            dto.TransactionDate);

        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var branchId = _currentBranchContext.BranchId;

        var outInQuery = context.CashBoxesOutIn
            .Include(x => x.CashBox)
            .Where(x =>
                x.Id == dto.Id &&
                !x.IsDeleted &&
                !x.CashBox.IsDeleted);

        if (branchId.HasValue)
        {
            outInQuery = outInQuery.Where(x =>
                x.CashBox.BranchId == branchId.Value);
        }

        var outIn = await outInQuery
            .FirstOrDefaultAsync(cancellationToken);

        if (outIn is null)
        {
            throw new InvalidOperationException(
                "مامەڵەکە نەدۆزرایەوە یان دەستگەیشتنت پێی نییە.");
        }

        // FIND MATCHING TRANSACTION BY SAME NUMBER

        var cashBoxTransaction =
            await context.CashBoxesTransactions
                .FirstOrDefaultAsync(x =>
                    x.InvoiceNumber == outIn.TransactionNumber &&
                    x.CashBoxId == outIn.CashBoxId &&
                    !x.IsDeleted,
                    cancellationToken);

        if (cashBoxTransaction is null)
        {
            throw new InvalidOperationException(
                "مامەڵەی هاوتا لە CashBoxTransaction نەدۆزرایەوە. نوێکردنەوە ڕەتکرایەوە بۆ پاراستنی هاوسەنگی داتا.");
        }

        // ONLY CASH IN / CASH OUT CAN BE UPDATED HERE

        if (cashBoxTransaction.TransactionType is not
            (CashBoxTransactionType.CashIn or
             CashBoxTransactionType.CashOut))
        {
            throw new InvalidOperationException(
                "ئەم جۆرە مامەڵەیە لەم بەشەدا نوێ ناکرێتەوە.");
        }

        if (outIn.Type is not
            (CashBoxTransactionType.CashIn or
             CashBoxTransactionType.CashOut))
        {
            throw new InvalidOperationException(
                "تەنها CashIn و CashOut لەم بەشەدا نوێ دەکرێنەوە.");
        }

        // GET TARGET CASHBOX

        var targetCashBox = await context.CashBoxes
            .Include(x => x.Currency)
            .FirstOrDefaultAsync(x =>
                x.Id == dto.CashBoxId &&
                !x.IsDeleted,
                cancellationToken);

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

        if (targetCashBox.BranchId != outIn.CashBox.BranchId)
        {
            throw new InvalidOperationException(
                "ناتوانیت مامەڵە بۆ خەزێنەی لقێکی تر بگوازیتەوە.");
        }

        // CURRENCY VALIDATION

        if (targetCashBox.CurrencyId != outIn.CashBox.CurrencyId)
        {
            throw new InvalidOperationException(
                "دراوی خەزێنەی نوێ دەبێت وەک دراوی خەزێنەی پێشوو بێت.");
        }

        await using var dbTransaction =
            await context.Database.BeginTransactionAsync(
                cancellationToken);

        try
        {
            // UPDATE OUT IN

            outIn.CashBoxId = targetCashBox.Id;
            outIn.CashBox = targetCashBox;
            outIn.Type = dto.Type;
            outIn.Amount = dto.Amount;
            outIn.TransactionDate = dto.TransactionDate;
            outIn.Note = dto.Note?.Trim();

            // UPDATE MATCHING CASHBOX TRANSACTION

            cashBoxTransaction.CashBoxId = targetCashBox.Id;
            cashBoxTransaction.TransactionType = dto.Type;
            cashBoxTransaction.Amount = dto.Amount;
            cashBoxTransaction.TransactionDate =
                dto.TransactionDate.ToDateTime(TimeOnly.MinValue);

            cashBoxTransaction.Description =
                dto.Type == CashBoxTransactionType.CashIn
                    ? "پارەدانەوە بۆ خەزێنە"
                    : "پارەدەرهێنان لە خەزێنە";

            cashBoxTransaction.Note = dto.Note?.Trim();

            await context.SaveChangesAsync(cancellationToken);

            await dbTransaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await dbTransaction.RollbackAsync(cancellationToken);
            throw;
        }

        return MapToDto(outIn);
    }

    // =========================================================
    // DELETE
    // =========================================================

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            return false;

        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var branchId = _currentBranchContext.BranchId;

        var query = context.CashBoxesOutIn
            .Include(x => x.CashBox)
            .Where(x =>
                x.Id == id &&
                !x.IsDeleted &&
                !x.CashBox.IsDeleted);

        if (branchId.HasValue)
        {
            query = query.Where(x =>
                x.CashBox.BranchId == branchId.Value);
        }

        var outIn = await query
            .FirstOrDefaultAsync(cancellationToken);

        if (outIn is null)
            return false;

        // FIND MATCHING CASHBOX TRANSACTION

        var cashBoxTransaction =
            await context.CashBoxesTransactions
                .FirstOrDefaultAsync(x =>
                    x.InvoiceNumber == outIn.TransactionNumber &&
                    x.CashBoxId == outIn.CashBoxId &&
                    !x.IsDeleted,
                    cancellationToken);

        if (cashBoxTransaction is null)
        {
            throw new InvalidOperationException(
                "مامەڵەی هاوتا لە CashBoxTransaction نەدۆزرایەوە. سڕینەوە ڕەتکرایەوە بۆ پاراستنی هاوسەنگی داتا.");
        }

        if (cashBoxTransaction.TransactionType is not
            (CashBoxTransactionType.CashIn or
             CashBoxTransactionType.CashOut))
        {
            throw new InvalidOperationException(
                "ئەم مامەڵەیە لەم بەشەدا ناسڕدرێتەوە.");
        }

        // SOFT DELETE BOTH ATOMICALLY

        await using var dbTransaction =
            await context.Database.BeginTransactionAsync(
                cancellationToken);

        try
        {
            context.CashBoxesOutIn.Remove(outIn);
            context.CashBoxesTransactions.Remove(cashBoxTransaction);

            await context.SaveChangesAsync(cancellationToken);

            await dbTransaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await dbTransaction.RollbackAsync(cancellationToken);
            throw;
        }

        return true;
    }

    // =========================================================
    // VALIDATION
    // =========================================================

    private static void ValidateTransaction(
        Guid cashBoxId,
        CashBoxTransactionType type,
        decimal amount,
        DateOnly transactionDate)
    {
        if (cashBoxId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "خەزێنە پێویستە.");
        }

        if (type is not
            (CashBoxTransactionType.CashIn or
             CashBoxTransactionType.CashOut))
        {
            throw new InvalidOperationException(
                "تەنها CashIn یان CashOut ڕێگەپێدراوە.");
        }

        if (amount <= 0)
        {
            throw new InvalidOperationException(
                "بڕی مامەڵە دەبێت لە سفر گەورەتر بێت.");
        }

        if (transactionDate == default)
        {
            throw new InvalidOperationException(
                "بەرواری مامەڵە پێویستە.");
        }
    }

    // =========================================================
    // MAP TO DTO
    // =========================================================

    private static CashBoxOutInDto MapToDto(
        CashBoxOutIn transaction)
    {
        return new CashBoxOutInDto
        {
            Id = transaction.Id,
            CashBoxId = transaction.CashBoxId,
            CashBoxName = transaction.CashBox?.Name ?? string.Empty,
            Type = transaction.Type,
            TransactionNumber = transaction.TransactionNumber,
            Amount = transaction.Amount,
            TransactionDate = transaction.TransactionDate,
            Note = transaction.Note,
            CreatedAt = transaction.CreatedAt
        };
    }
}
