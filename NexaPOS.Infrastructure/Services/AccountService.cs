using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.Account;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities;
using NexaPOS.Domain.Enums;
using NexaPOS.Infrastructure.Persistence;

namespace NexaPOS.Infrastructure.Services;

public class AccountService : IAccountService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
    private readonly IUserBranchService _userBranchService;
    private readonly ICurrentBranchContext _currentBranchContext;
    private readonly INumberingService _numberingService;

    public AccountService(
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
        Guid? requestedBranchId,
        CancellationToken cancellationToken = default)
    {
        await _currentBranchContext.InitializeAsync();

        var isAdmin =
            await _userBranchService.IsAdminAsync();

        // =====================================================
        // NON-ADMIN
        // =====================================================

        if (!isAdmin)
        {
            var branchId =
                _currentBranchContext.BranchId;

            if (!branchId.HasValue)
            {
                throw new UnauthorizedAccessException(
                    "بەکارهێنەر بە هیچ لقێکەوە پەیوەندی نییە.");
            }

            return branchId.Value;
        }

        // =====================================================
        // ADMIN + SELECTED BRANCH
        // =====================================================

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

        // =====================================================
        // ADMIN + ALL BRANCHES
        // =====================================================

        return requestedBranchId;
    }

    // =========================================================
    // GET ALL
    // =========================================================

    public async Task<List<AccountDto>> GetAllAsync()
    {
        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var branchId =
            _currentBranchContext.BranchId;

        var query =
            context.Accounts
                .AsNoTracking()
                .Include(x => x.Branch)
                .Where(x => !x.IsDeleted)
                .AsQueryable();

        // -----------------------------------------------------
        // Selected Branch
        // -----------------------------------------------------

        if (branchId.HasValue)
        {
            query =
                query.Where(x =>
                    x.BranchId == branchId.Value);
        }

        return await query
            .OrderBy(x => x.AccountNumber)
            .ThenBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Select(x => new AccountDto
            {
                Id =
                    x.Id,

                AccountNumber =
                    x.AccountNumber,

                Name =
                    x.Name,

                Phone =
                    x.Phone,

                Address =
                    x.Address,

                Notes =
                    x.Notes,

                IsCustomer =
                    x.IsCustomer,

                IsSupplier =
                    x.IsSupplier,

                IsExpense =
                    x.IsExpense,

                IsOther =
                    x.IsOther,

                OpeningBalance =
                    x.OpeningBalance,

                IsActive =
                    x.IsActive,

                BranchId =
                    x.BranchId,

                BranchName =
                    x.Branch != null
                        ? x.Branch.Name
                        : null,

                CreatedAt =
                    x.CreatedAt,

                UpdatedAt =
                    x.UpdatedAt
            })
            .ToListAsync();
    }

    // =========================================================
    // GET BY ID
    // =========================================================

    public async Task<AccountDto?> GetByIdAsync(Guid id)
    {
        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var branchId =
            _currentBranchContext.BranchId;

        var query =
            context.Accounts
                .AsNoTracking()
                .Include(x => x.Branch)
                .Where(x =>
                    x.Id == id &&
                    !x.IsDeleted)
                .AsQueryable();

        // -----------------------------------------------------
        // Selected Branch
        // -----------------------------------------------------

        if (branchId.HasValue)
        {
            query =
                query.Where(x =>
                    x.BranchId == branchId.Value);
        }

        return await query
            .Select(x => new AccountDto
            {
                Id =
                    x.Id,

                AccountNumber =
                    x.AccountNumber,

                Name =
                    x.Name,

                Phone =
                    x.Phone,

                Address =
                    x.Address,

                Notes =
                    x.Notes,

                IsCustomer =
                    x.IsCustomer,

                IsSupplier =
                    x.IsSupplier,

                IsExpense =
                    x.IsExpense,

                IsOther =
                    x.IsOther,

                OpeningBalance =
                    x.OpeningBalance,

                IsActive =
                    x.IsActive,

                BranchId =
                    x.BranchId,

                BranchName =
                    x.Branch != null
                        ? x.Branch.Name
                        : null,

                CreatedAt =
                    x.CreatedAt,

                UpdatedAt =
                    x.UpdatedAt
            })
            .FirstOrDefaultAsync();
    }

    // =========================================================
    // CREATE
    // =========================================================

    public async Task<AccountDto> CreateAsync(
        CreateAccountDto dto)
    {
        if (dto is null)
        {
            throw new ArgumentNullException(nameof(dto));
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new InvalidOperationException(
                "ناوی حیساب پێویستە.");
        }

        await _currentBranchContext.InitializeAsync();

        var accountBranchId =
            await GetEffectiveBranchIdAsync(
                dto.BranchId);

        // -----------------------------------------------------
        // Account MUST have a concrete branch
        // -----------------------------------------------------

        if (!accountBranchId.HasValue)
        {
            throw new InvalidOperationException(
                "پێش دروستکردنی حیساب دەبێت لقێک هەڵبژێردرێت.");
        }

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        // -----------------------------------------------------
        // Validate Branch
        // -----------------------------------------------------

        var branch =
            await context.Branches
                .FirstOrDefaultAsync(
                    x =>
                        x.Id == accountBranchId.Value &&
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

        // -----------------------------------------------------
        // Generate Account Number
        // -----------------------------------------------------

        var accountNumber =
            await _numberingService.GetNextCodeAsync(
                accountBranchId.Value,
                NumberingType.Account);

        // -----------------------------------------------------
        // Create Account
        // -----------------------------------------------------

        var account =
            new Account
            {
                Id =
                    Guid.NewGuid(),

                AccountNumber =
                    accountNumber,

                Name =
                    dto.Name.Trim(),

                Phone =
                    dto.Phone,

                Address =
                    dto.Address,

                Notes =
                    dto.Notes,

                IsCustomer =
                    dto.IsCustomer,

                IsSupplier =
                    dto.IsSupplier,

                IsExpense =
                    dto.IsExpense,

                IsOther =
                    dto.IsOther,

                OpeningBalance =
                    dto.OpeningBalance,

                IsActive =
                    dto.IsActive,

                BranchId =
                    accountBranchId.Value,

                Branch =
                    branch
            };

        context.Accounts.Add(account);

        // =====================================================
        // OPENING BALANCE
        // =====================================================

        if (!dto.OpeningBalanceCurrencyId.HasValue)
        {
            throw new InvalidOperationException(
                "دراوی بڕی سەرەتایی پێویستە.");
        }

        var currencyExists =
            await context.Currencies
                .AnyAsync(
                    x =>
                        x.Id ==
                        dto.OpeningBalanceCurrencyId.Value);

        if (!currencyExists)
        {
            throw new InvalidOperationException(
                "دراوی بڕی سەرەتایی نەدۆزرایەوە.");
        }

        var openingTransaction =
            new FinancialTransaction
            {
                Id =
                    Guid.NewGuid(),

                AccountId =
                    account.Id,

                CurrencyId =
                    dto.OpeningBalanceCurrencyId.Value,

                Amount =
                    Math.Abs(dto.OpeningBalance),

                Type =
                    FinancialTransactionType.OpeningBalance,

                ReferenceNumber =
                    await _numberingService.GetNextCodeAsync(
                        accountBranchId.Value,
                        NumberingType.AccountOpeningBalance),

                Description =
                    "بڕی سەرەتایی حیساب",

                Date =
                    DateTime.UtcNow
            };

        context.FinancialTransactions.Add(
            openingTransaction);

        // =====================================================
        // SAVE
        // =====================================================

        await context.SaveChangesAsync();

        return MapToDto(account);
    }

    // =========================================================
    // UPDATE
    // =========================================================

    public async Task<AccountDto?> UpdateAsync(
        UpdateAccountDto dto)
    {
        if (dto is null)
        {
            throw new ArgumentNullException(nameof(dto));
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new InvalidOperationException(
                "ناوی حیساب پێویستە.");
        }

        await _currentBranchContext.InitializeAsync();

        var currentBranchId =
            _currentBranchContext.BranchId;

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var query =
            context.Accounts
                .Include(x => x.Branch)
                .Where(x =>
                    x.Id == dto.Id &&
                    !x.IsDeleted)
                .AsQueryable();

        // -----------------------------------------------------
        // Selected Branch
        // -----------------------------------------------------

        if (currentBranchId.HasValue)
        {
            query =
                query.Where(x =>
                    x.BranchId == currentBranchId.Value);
        }

        var account =
            await query.FirstOrDefaultAsync();

        if (account is null)
        {
            return null;
        }

        // -----------------------------------------------------
        // ACCOUNT BRANCH CANNOT BE CHANGED
        // -----------------------------------------------------

        if (dto.BranchId.HasValue &&
            dto.BranchId.Value != account.BranchId)
        {
            throw new UnauthorizedAccessException(
                "ناتوانیت لقەی حیساب بگۆڕیت.");
        }

        // -----------------------------------------------------
        // BASIC INFORMATION
        // -----------------------------------------------------

        account.Name =
            dto.Name.Trim();

        account.Phone =
            dto.Phone;

        account.Address =
            dto.Address;

        account.Notes =
            dto.Notes;

        account.IsCustomer =
            dto.IsCustomer;

        account.IsSupplier =
            dto.IsSupplier;

        account.IsExpense =
            dto.IsExpense;

        account.IsOther =
            dto.IsOther;

        account.IsActive =
            dto.IsActive;

        // -----------------------------------------------------
        // SAVE
        // -----------------------------------------------------

        await context.SaveChangesAsync();

        return MapToDto(account);
    }

    // =========================================================
    // DELETE
    // =========================================================

    public async Task<bool> DeleteAsync(Guid id)
    {
        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var branchId =
            _currentBranchContext.BranchId;

        var query =
            context.Accounts
                .Where(x =>
                    x.Id == id &&
                    !x.IsDeleted)
                .AsQueryable();

        // -----------------------------------------------------
        // Selected Branch
        // -----------------------------------------------------

        if (branchId.HasValue)
        {
            query =
                query.Where(x =>
                    x.BranchId == branchId.Value);
        }

        var account =
            await query.FirstOrDefaultAsync();

        if (account is null)
        {
            return false;
        }

        // -----------------------------------------------------
        // Financial Transactions
        // -----------------------------------------------------

        var hasTransactions =
            await context.FinancialTransactions
                .AnyAsync(
                    x =>
                        x.AccountId == id &&
                        !x.IsDeleted);

        if (hasTransactions)
        {
            throw new InvalidOperationException(
                "حیسابێک کە مامەڵەی دارایی هەیە ناتوانرێت بسڕدرەوە.");
        }

        // -----------------------------------------------------
        // DELETE
        // -----------------------------------------------------

        context.Accounts.Remove(account);

        await context.SaveChangesAsync();

        return true;
    }

    // =========================================================
    // GET BALANCES
    // =========================================================

    public async Task<List<AccountBalanceDto>> GetBalancesAsync(
        Guid accountId)
    {
        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var branchId =
            _currentBranchContext.BranchId;

        var accountQuery =
            context.Accounts
                .AsNoTracking()
                .Where(x =>
                    x.Id == accountId &&
                    !x.IsDeleted)
                .AsQueryable();

        // -----------------------------------------------------
        // Selected Branch
        // -----------------------------------------------------

        if (branchId.HasValue)
        {
            accountQuery =
                accountQuery.Where(x =>
                    x.BranchId == branchId.Value);
        }

        var accountExists =
            await accountQuery.AnyAsync();

        if (!accountExists)
        {
            return new List<AccountBalanceDto>();
        }

        var transactions =
            await context.FinancialTransactions
                .AsNoTracking()
                .Include(x => x.Currency)
                .Where(x =>
                    x.AccountId == accountId &&
                    !x.IsDeleted)
                .ToListAsync();

        return transactions
            .GroupBy(x => new
            {
                x.CurrencyId,

                CurrencyCode =
                    x.Currency != null
                        ? x.Currency.Code
                        : string.Empty
            })
            .Select(group =>
            {
                decimal balance = 0;

                foreach (var transaction in group)
                {
                    balance =
                        IsIncoming(transaction.Type)
                            ? balance + transaction.Amount
                            : balance - transaction.Amount;
                }

                return new AccountBalanceDto
                {
                    CurrencyId =
                        group.Key.CurrencyId,

                    CurrencyCode =
                        group.Key.CurrencyCode,

                    Balance =
                        balance
                };
            })
            .OrderBy(x => x.CurrencyCode)
            .ToList();
    }

    // =========================================================
    // GET STATEMENT
    // =========================================================

    public async Task<List<AccountStatementDto>> GetStatementAsync(
        Guid accountId,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        FinancialTransactionType? transactionType = null)
    {
        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var branchId =
            _currentBranchContext.BranchId;

        var accountQuery =
            context.Accounts
                .AsNoTracking()
                .Where(x =>
                    x.Id == accountId &&
                    !x.IsDeleted)
                .AsQueryable();

        if (branchId.HasValue)
        {
            accountQuery =
                accountQuery.Where(x =>
                    x.BranchId == branchId.Value);
        }

        var accountExists =
            await accountQuery.AnyAsync();

        if (!accountExists)
        {
            return new List<AccountStatementDto>();
        }

        var from =
            fromDate?.Date;

        var to =
            toDate?.Date.AddDays(1);

        var query =
            context.FinancialTransactions
                .AsNoTracking()
                .Include(x => x.Currency)
                .Where(x =>
                    x.AccountId == accountId &&
                    !x.IsDeleted);

        if (to.HasValue)
        {
            query =
                query.Where(x =>
                    x.Date < to.Value);
        }

        var transactions =
            await query
                .OrderBy(x => x.CurrencyId)
                .ThenBy(x => x.Date)
                .ThenBy(x => x.Id)
                .ToListAsync();

        var result =
            new List<AccountStatementDto>();

        foreach (var currencyGroup in
                 transactions.GroupBy(x => new
                 {
                     x.CurrencyId,

                     CurrencyCode =
                         x.Currency != null
                             ? x.Currency.Code
                             : string.Empty
                 }))
        {
            decimal balance = 0;

            int rowNumber = 1;

            foreach (var transaction in
                     currencyGroup
                         .OrderBy(x => x.Date)
                         .ThenBy(x => x.Id))
            {
                var incoming =
                    IsIncoming(transaction.Type);

                balance =
                    incoming
                        ? balance + transaction.Amount
                        : balance - transaction.Amount;

                if (from.HasValue &&
                    transaction.Date < from.Value)
                {
                    continue;
                }

                if (transactionType.HasValue &&
                    transaction.Type != transactionType.Value)
                {
                    continue;
                }

                // هێنانی ناوی بەکارهێنەر لە ڕێگەی CreatedBy ـەوە
                string? userName = null;
                if (!string.IsNullOrWhiteSpace(transaction.CreatedBy))
                {
                    userName = await context.Users
                        .Where(u => u.Id.ToString() == transaction.CreatedBy)
                        .Select(u => u.UserName)
                        .FirstOrDefaultAsync();
                }

                result.Add(
                    new AccountStatementDto
                    {
                        RowNumber =
                            rowNumber,

                        TransactionId =
                            transaction.Id,

                        ReferenceNumber =
                            transaction.ReferenceNumber,

                        Date =
                            transaction.Date,

                        TransactionType =
                            transaction.Type,

                        Description =
                            transaction.Description,

                        Amount =
                            transaction.Amount,

                        Direction =
                            incoming
                                ? "هات"
                                : "دەرچوو",

                        CreatedBy =
                            transaction.CreatedBy,

                        UserName =
                            userName,

                        Balance =
                            balance,

                        CurrencyId =
                            transaction.CurrencyId,

                        CurrencyCode =
                            currencyGroup.Key.CurrencyCode
                    });

                rowNumber++;
            }
        }

        return result
            .OrderBy(x => x.CurrencyCode)
            .ThenBy(x => x.Date)
            .ThenBy(x => x.RowNumber)
            .ToList();
    }

    // =========================================================
    // GET STATEMENT SUMMARIES
    // =========================================================

    public async Task<List<AccountStatementSummaryDto>>
        GetStatementSummariesAsync(
            Guid accountId,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            FinancialTransactionType? transactionType = null)
    {
        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var branchId =
            _currentBranchContext.BranchId;

        var accountQuery =
            context.Accounts
                .AsNoTracking()
                .Where(x =>
                    x.Id == accountId &&
                    !x.IsDeleted)
                .AsQueryable();

        if (branchId.HasValue)
        {
            accountQuery =
                accountQuery.Where(x =>
                    x.BranchId == branchId.Value);
        }

        var accountExists =
            await accountQuery.AnyAsync();

        if (!accountExists)
        {
            return new List<AccountStatementSummaryDto>();
        }

        var from =
            fromDate?.Date;

        var to =
            toDate?.Date.AddDays(1);

        var query =
            context.FinancialTransactions
                .AsNoTracking()
                .Include(x => x.Currency)
                .Where(x =>
                    x.AccountId == accountId &&
                    !x.IsDeleted);

        if (to.HasValue)
        {
            query =
                query.Where(x =>
                    x.Date < to.Value);
        }

        var transactions =
            await query
                .OrderBy(x => x.CurrencyId)
                .ThenBy(x => x.Date)
                .ThenBy(x => x.Id)
                .ToListAsync();

        var summaries =
            new List<AccountStatementSummaryDto>();

        foreach (var currencyGroup in
                 transactions.GroupBy(x => new
                 {
                     x.CurrencyId,

                     CurrencyCode =
                         x.Currency != null
                             ? x.Currency.Code
                             : string.Empty
                 }))
        {
            decimal openingBalance = 0;
            decimal totalIncoming = 0;
            decimal totalOutgoing = 0;

            foreach (var transaction in
                     currencyGroup
                         .OrderBy(x => x.Date)
                         .ThenBy(x => x.Id))
            {
                var incoming =
                    IsIncoming(transaction.Type);

                if (from.HasValue &&
                    transaction.Date < from.Value)
                {
                    openingBalance =
                        incoming
                            ? openingBalance + transaction.Amount
                            : openingBalance - transaction.Amount;

                    continue;
                }

                if (transactionType.HasValue &&
                    transaction.Type != transactionType.Value)
                {
                    continue;
                }

                if (incoming)
                {
                    totalIncoming +=
                        transaction.Amount;
                }
                else
                {
                    totalOutgoing +=
                        transaction.Amount;
                }
            }

            var closingBalance =
                openingBalance +
                totalIncoming -
                totalOutgoing;

            summaries.Add(
                new AccountStatementSummaryDto
                {
                    CurrencyId =
                        currencyGroup.Key.CurrencyId,

                    CurrencyCode =
                        currencyGroup.Key.CurrencyCode,

                    OpeningBalance =
                        openingBalance,

                    TotalIncoming =
                        totalIncoming,

                    TotalOutgoing =
                        totalOutgoing,

                    ClosingBalance =
                        closingBalance
                });
        }

        return summaries
            .OrderBy(x => x.CurrencyCode)
            .ToList();
    }

    // =========================================================
    // IS INCOMING
    // =========================================================

    private static bool IsIncoming(
        FinancialTransactionType type)
    {
        return type switch
        {
            FinancialTransactionType.OpeningBalance
                => true,

            FinancialTransactionType.Purchase
                => true,

            FinancialTransactionType.PurchaseDiscount
                => false,

            FinancialTransactionType.Sale
                => false,

            FinancialTransactionType.SaleDiscount
                => true,

            FinancialTransactionType.Payment
                => false,

            FinancialTransactionType.PaymentDiscount
                => true,

            FinancialTransactionType.Receipt
                => true,

            FinancialTransactionType.ReceiptDiscount
                => false,

            FinancialTransactionType.Return
                => true,

            FinancialTransactionType.DamageAdjustment
                => false,

            FinancialTransactionType.Adjustment
                => true,

            FinancialTransactionType.Other
                => true,

            _ => false
        };
    }

    // =========================================================
    // MAP ACCOUNT TO DTO
    // =========================================================

    private static AccountDto MapToDto(
        Account account)
    {
        return new AccountDto
        {
            Id =
                account.Id,

            AccountNumber =
                account.AccountNumber,

            Name =
                account.Name,

            Phone =
                account.Phone,

            Address =
                account.Address,

            Notes =
                account.Notes,

            IsCustomer =
                account.IsCustomer,

            IsSupplier =
                account.IsSupplier,

            IsExpense =
                account.IsExpense,

            IsOther =
                account.IsOther,

            OpeningBalance =
                account.OpeningBalance,

            IsActive =
                account.IsActive,

            BranchId =
                account.BranchId,

            BranchName =
                account.Branch?.Name,

            CreatedAt =
                account.CreatedAt,

            UpdatedAt =
                account.UpdatedAt
        };
    }
}