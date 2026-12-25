
using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.CashBox;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities.CashBoxEntities;
using NexaPOS.Domain.Enums;
using NexaPOS.Infrastructure.Persistence;

namespace NexaPOS.Infrastructure.Services;

public class CashBoxService : ICashBoxService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
    private readonly IUserBranchService _userBranchService;
    private readonly ICurrentBranchContext _currentBranchContext;
    private readonly INumberingService _numberingService;

    public CashBoxService(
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
    // BRANCH SCOPE
    // =========================================================

    private async Task<Guid?> GetEffectiveBranchIdAsync(
        Guid? requestedBranchId)
    {
        await _currentBranchContext.InitializeAsync();

        var isAdmin =
            await _userBranchService.IsAdminAsync();

        if (!isAdmin)
        {
            var branchId = _currentBranchContext.BranchId;

            if (!branchId.HasValue)
            {
                throw new UnauthorizedAccessException(
                    "بەکارهێنەر بە هیچ لقێکەوە پەیوەندی نییە.");
            }

            return branchId.Value;
        }

        if (!_currentBranchContext.IsAllBranches)
        {
            var currentBranchId =
                _currentBranchContext.BranchId;

            if (!currentBranchId.HasValue)
            {
                throw new UnauthorizedAccessException(
                    "لقی ئێستا دیاری نەکراوە.");
            }

            if (requestedBranchId.HasValue &&
                requestedBranchId.Value != currentBranchId.Value)
            {
                throw new UnauthorizedAccessException(
                    "ناتوانیت لە دەرەوەی لقی ئێستا کار بکەیت.");
            }

            return currentBranchId.Value;
        }

        return requestedBranchId;
    }

    // =========================================================
    // GET ALL
    // =========================================================

    public async Task<List<CashBoxDto>> GetAllAsync()
    {
        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var branchId =
            _currentBranchContext.BranchId;

        var query = context.CashBoxes
            .AsNoTracking()
            .Include(x => x.Branch)
            .Include(x => x.Currency)
            .Where(x => !x.IsDeleted);

        if (branchId.HasValue)
        {
            query = query.Where(x =>
                x.BranchId == branchId.Value);
        }

        var cashBoxes = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .ToListAsync();

        if (cashBoxes.Count == 0)
            return new List<CashBoxDto>();

        var cashBoxIds =
            cashBoxes.Select(x => x.Id).ToList();

        var openingTransactions =
            await context.CashBoxesTransactions
                .AsNoTracking()
                .Where(x =>
                    cashBoxIds.Contains(x.CashBoxId) &&
                    x.TransactionType ==
                        CashBoxTransactionType.OpeningBalance &&
                    !x.IsDeleted)
                .ToListAsync();

        var openingLookup =
            openingTransactions.ToDictionary(
                x => x.CashBoxId);

        return cashBoxes.Select(cashBox =>
        {
            openingLookup.TryGetValue(
                cashBox.Id,
                out var openingTransaction);

            return MapToDto(
                cashBox,
                openingTransaction);

        }).ToList();
    }

    // =========================================================
    // GET BY ID
    // =========================================================

    public async Task<CashBoxDto?> GetByIdAsync(Guid id)
    {
        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var branchId =
            _currentBranchContext.BranchId;

        var query = context.CashBoxes
            .AsNoTracking()
            .Include(x => x.Branch)
            .Include(x => x.Currency)
            .Where(x =>
                x.Id == id &&
                !x.IsDeleted);

        if (branchId.HasValue)
        {
            query = query.Where(x =>
                x.BranchId == branchId.Value);
        }

        var cashBox =
            await query.FirstOrDefaultAsync();

        if (cashBox is null)
            return null;

        var openingTransaction =
            await context.CashBoxesTransactions
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.CashBoxId == cashBox.Id &&
                    x.TransactionType ==
                        CashBoxTransactionType.OpeningBalance &&
                    !x.IsDeleted);

        return MapToDto(
            cashBox,
            openingTransaction);
    }

    // =========================================================
    // CREATE
    // =========================================================

    public async Task<CashBoxDto> CreateAsync(
        CreateCashBoxDto dto)
    {
        if (dto is null)
            throw new ArgumentNullException(nameof(dto));

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new InvalidOperationException(
                "ناوی خەزێنە پێویستە.");
        }

        if (dto.CurrencyId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "دراوی خەزێنە پێویستە.");
        }

        if (dto.OpeningBalance < 0)
        {
            throw new InvalidOperationException(
                "بڕی سەرەتایی ناتوانێت نەرێنی بێت.");
        }

        if (dto.OpeningBalanceDate == default)
        {
            throw new InvalidOperationException(
                "بەرواری بڕی سەرەتایی پێویستە.");
        }

        var cashBoxBranchId =
            await GetEffectiveBranchIdAsync(dto.BranchId);

        if (!cashBoxBranchId.HasValue)
        {
            throw new InvalidOperationException(
                "پێش دروستکردنی خەزێنە دەبێت لقێک هەڵبژێردرێت.");
        }

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        // VALIDATE BRANCH

        var branch =
            await context.Branches
                .FirstOrDefaultAsync(x =>
                    x.Id == cashBoxBranchId.Value &&
                    !x.IsDeleted);

        if (branch is null)
        {
            throw new InvalidOperationException(
                "لقەکە نەدۆزرایەوە.");
        }

        if (!branch.IsActive)
        {
            throw new InvalidOperationException(
                "ئەم لقە چالاک نییە.");
        }

        // VALIDATE CURRENCY

        var currency =
            await context.Currencies
                .FirstOrDefaultAsync(x =>
                    x.Id == dto.CurrencyId);

        if (currency is null)
        {
            throw new InvalidOperationException(
                "دراوی خەزێنە نەدۆزرایەوە.");
        }

        // GENERATE OPENING BALANCE NUMBER

        var OpenAccount =
            await _numberingService.GetNextCodeAsync(
                cashBoxBranchId.Value,
                NumberingType.AccountOpeningBalance);

        var transactionNumber =
            await _numberingService.GetNextCodeAsync(
        cashBoxBranchId.Value,
        NumberingType.CashBoxTransaction);

        // CREATE CASHBOX

        var cashBox = new CashBox
        {
            Id = Guid.NewGuid(),
            Name = dto.Name.Trim(),
            Description = dto.Description,
            BranchId = cashBoxBranchId.Value,
            CurrencyId = dto.CurrencyId,
            IsActive = dto.IsActive
        };

        // CREATE OPENING BALANCE TRANSACTION

        var openingTransaction =
            new CashBoxTransaction
            {
                Id = Guid.NewGuid(),
                CashBoxId = cashBox.Id,
                TransactionType =
                    CashBoxTransactionType.OpeningBalance,
                TransactionNumber = transactionNumber,
                InvoiceNumber = OpenAccount,
                Amount = dto.OpeningBalance,
                TransactionDate = dto.OpeningBalanceDate,
                Description = "بڕی سەرەتایی خەزێنە"
            };

        // SAVE ATOMICALLY

        await using var dbTransaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            context.CashBoxes.Add(cashBox);

            context.CashBoxesTransactions.Add(
                openingTransaction);

            await context.SaveChangesAsync();

            await dbTransaction.CommitAsync();
        }
        catch
        {
            await dbTransaction.RollbackAsync();
            throw;
        }

        cashBox.Branch = branch;
        cashBox.Currency = currency;

        return MapToDto(
            cashBox,
            openingTransaction);
    }

    // =========================================================
    // UPDATE
    // =========================================================

    public async Task<CashBoxDto?> UpdateAsync(
        UpdateCashBoxDto dto)
    {
        if (dto is null)
            throw new ArgumentNullException(nameof(dto));

        if (dto.Id == Guid.Empty)
        {
            throw new InvalidOperationException(
                "ناسنامەی خەزێنە نادروستە.");
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new InvalidOperationException(
                "ناوی خەزێنە پێویستە.");
        }

        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var branchId =
            _currentBranchContext.BranchId;

        var query = context.CashBoxes
            .Include(x => x.Branch)
            .Include(x => x.Currency)
            .Where(x =>
                x.Id == dto.Id &&
                !x.IsDeleted);

        if (branchId.HasValue)
        {
            query = query.Where(x =>
                x.BranchId == branchId.Value);
        }

        var cashBox =
            await query.FirstOrDefaultAsync();

        if (cashBox is null)
            return null;

        // BRANCH CANNOT BE CHANGED

        if (dto.BranchId.HasValue &&
            dto.BranchId.Value != cashBox.BranchId)
        {
            throw new UnauthorizedAccessException(
                "ناتوانیت لقی خەزێنە بگۆڕیت.");
        }

        // BASE CURRENCY CANNOT BE CHANGED

        if (dto.CurrencyId != cashBox.CurrencyId)
        {
            throw new InvalidOperationException(
                "دراوی بنەڕەتی خەزێنە ناتوانرێت بگۆڕدرێت.");
        }

        // UPDATE BASIC INFORMATION

        cashBox.Name = dto.Name.Trim();
        cashBox.Description = dto.Description;
        cashBox.IsActive = dto.IsActive;

        await context.SaveChangesAsync();

        // GET ORIGINAL OPENING BALANCE

        var openingTransaction =
            await context.CashBoxesTransactions
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.CashBoxId == cashBox.Id &&
                    x.TransactionType ==
                        CashBoxTransactionType.OpeningBalance &&
                    !x.IsDeleted);

        return MapToDto(
            cashBox,
            openingTransaction);
    }

    // =========================================================
    // DELETE
    // =========================================================

    public async Task<bool> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return false;

        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var branchId =
            _currentBranchContext.BranchId;

        var query = context.CashBoxes
            .Where(x =>
                x.Id == id &&
                !x.IsDeleted);

        if (branchId.HasValue)
        {
            query = query.Where(x =>
                x.BranchId == branchId.Value);
        }

        var cashBox =
            await query.FirstOrDefaultAsync();

        if (cashBox is null)
            return false;

        // CHECK TRANSACTIONS

        var hasTransactions =
            await context.CashBoxesTransactions
                .AnyAsync(x =>
                    x.CashBoxId == id);

        if (hasTransactions)
        {
            throw new InvalidOperationException(
                "خەزێنەیەک کە مامەڵەی دارایی هەیە ناتوانرێت بسڕدرێتەوە.");
        }

        context.CashBoxes.Remove(cashBox);

        await context.SaveChangesAsync();

        return true;
    }

    // =========================================================
    // GET BALANCE
    // =========================================================

    public async Task<decimal> GetBalanceAsync(
        Guid cashBoxId)
    {
        if (cashBoxId == Guid.Empty)
            throw new ArgumentException(
                "ناسنامەی خەزێنە نادروستە.",
                nameof(cashBoxId));

        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var branchId =
            _currentBranchContext.BranchId;

        var cashBoxQuery = context.CashBoxes
            .AsNoTracking()
            .Where(x =>
                x.Id == cashBoxId &&
                !x.IsDeleted);

        if (branchId.HasValue)
        {
            cashBoxQuery = cashBoxQuery.Where(x =>
                x.BranchId == branchId.Value);
        }

        var cashBoxExists =
            await cashBoxQuery.AnyAsync();

        if (!cashBoxExists)
        {
            throw new InvalidOperationException(
                "خەزێنەکە نەدۆزرایەوە یان دەستگەیشتنت پێی نییە.");
        }

        var transactions =
            await context.CashBoxesTransactions
                .AsNoTracking()
                .Where(x =>
                    x.CashBoxId == cashBoxId &&
                    !x.IsDeleted)
                .ToListAsync();

        decimal balance = 0;

        foreach (var transaction in transactions)
        {
            balance +=
                IsIncoming(transaction.TransactionType)
                    ? transaction.Amount
                    : -transaction.Amount;
        }

        return balance;
    }

    // =========================================================
    // IS INCOMING
    // =========================================================

    private static bool IsIncoming(
        CashBoxTransactionType type)
    {
        return type switch
        {
            CashBoxTransactionType.OpeningBalance => true,
            CashBoxTransactionType.CashIn => true,
            CashBoxTransactionType.Sales => true,
            CashBoxTransactionType.TransferIn => true,
            CashBoxTransactionType.CustomerPayment => true,

            CashBoxTransactionType.CashOut => false,
            CashBoxTransactionType.PurchasePayment => false,
            CashBoxTransactionType.Expense => false,
            CashBoxTransactionType.TransferOut => false,
            CashBoxTransactionType.CustomerRefund => false,

            _ => throw new InvalidOperationException(
                "جۆری مامەڵەی خەزێنە ناسراو نییە.")
        };
    }

    // =========================================================
    // MAP TO DTO
    // =========================================================

    private static CashBoxDto MapToDto(
        CashBox cashBox,
        CashBoxTransaction? openingTransaction = null)
    {
        return new CashBoxDto
        {
            Id = cashBox.Id,
            Name = cashBox.Name,
            Description = cashBox.Description,

            BranchId = cashBox.BranchId,
            BranchName = cashBox.Branch?.Name,

            CurrencyId = cashBox.CurrencyId,
            CurrencyCode = cashBox.Currency?.Code ?? string.Empty,

            OpeningBalance =
                openingTransaction?.Amount ?? 0,

            OpeningBalanceDate =
                openingTransaction?.TransactionDate ?? default,

            IsActive = cashBox.IsActive,

            CreatedAt = cashBox.CreatedAt,
            UpdatedAt = cashBox.UpdatedAt
        };
    }
}
