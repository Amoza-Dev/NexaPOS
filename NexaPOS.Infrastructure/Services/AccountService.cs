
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

        var isAdmin = await _userBranchService.IsAdminAsync();

        if (!isAdmin)
        {
            var branchId = _currentBranchContext.BranchId;

            if (!branchId.HasValue)
                throw new UnauthorizedAccessException(
                    "بەکارهێنەر بە هیچ لقێکەوە پەیوەندی نییە.");

            return branchId.Value;
        }

        if (!_currentBranchContext.IsAllBranches)
        {
            var currentBranchId = _currentBranchContext.BranchId;

            if (!currentBranchId.HasValue)
                throw new UnauthorizedAccessException(
                    "لقی ئێستا دیاری نەکراوە.");

            if (requestedBranchId.HasValue &&
                requestedBranchId.Value != currentBranchId.Value)
                throw new UnauthorizedAccessException(
                    "ناتوانیت لە دەرەوەی لقی ئێستا کار بکەیت.");

            return currentBranchId.Value;
        }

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

        var branchId = _currentBranchContext.BranchId;

        var query = context.Accounts
            .AsNoTracking()
            .Include(x => x.Branch)
            .Include(x => x.Currency)
            .Where(x => !x.IsDeleted)
            .AsQueryable();

        if (branchId.HasValue)
            query = query.Where(x => x.BranchId == branchId.Value);

        return await query
            .OrderBy(x => x.AccountNumber)
            .ThenBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Select(x => new AccountDto
            {
                Id = x.Id,
                AccountNumber = x.AccountNumber,
                Name = x.Name,
                Phone = x.Phone,
                Address = x.Address,
                Notes = x.Notes,

                IsCustomer = x.IsCustomer,
                IsSupplier = x.IsSupplier,
                IsExpense = x.IsExpense,
                IsOther = x.IsOther,

                OpeningBalance = x.OpeningBalance,
                IsActive = x.IsActive,

                BranchId = x.BranchId,
                BranchName = x.Branch != null ? x.Branch.Name : null,

                CurrencyId = x.CurrencyId,
                CurrencyCode = x.Currency != null ? x.Currency.Code : null,
                CurrencyName = x.Currency != null ? x.Currency.Name : null,
                CurrencySymbol = x.Currency != null ? x.Currency.Symbol : null,

                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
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

        var branchId = _currentBranchContext.BranchId;

        var query = context.Accounts
            .AsNoTracking()
            .Include(x => x.Branch)
            .Include(x => x.Currency)
            .Where(x => x.Id == id && !x.IsDeleted)
            .AsQueryable();

        if (branchId.HasValue)
            query = query.Where(x => x.BranchId == branchId.Value);

        return await query
            .Select(x => new AccountDto
            {
                Id = x.Id,
                AccountNumber = x.AccountNumber,
                Name = x.Name,
                Phone = x.Phone,
                Address = x.Address,
                Notes = x.Notes,

                IsCustomer = x.IsCustomer,
                IsSupplier = x.IsSupplier,
                IsExpense = x.IsExpense,
                IsOther = x.IsOther,

                OpeningBalance = x.OpeningBalance,
                IsActive = x.IsActive,

                BranchId = x.BranchId,
                BranchName = x.Branch != null ? x.Branch.Name : null,

                CurrencyId = x.CurrencyId,
                CurrencyCode = x.Currency != null ? x.Currency.Code : null,
                CurrencyName = x.Currency != null ? x.Currency.Name : null,
                CurrencySymbol = x.Currency != null ? x.Currency.Symbol : null,

                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .FirstOrDefaultAsync();
    }

    // =========================================================
    // CREATE
    // =========================================================

    public async Task<AccountDto> CreateAsync(CreateAccountDto dto)
    {
        if (dto is null)
            throw new ArgumentNullException(nameof(dto));

        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new InvalidOperationException("ناوی حیساب پێویستە.");

        await _currentBranchContext.InitializeAsync();

        var accountBranchId =
            await GetEffectiveBranchIdAsync(dto.BranchId);

        if (!accountBranchId.HasValue)
            throw new InvalidOperationException(
                "پێش دروستکردنی حیساب دەبێت لقێک هەڵبژێردرێت.");

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var branch = await context.Branches
            .FirstOrDefaultAsync(x =>
                x.Id == accountBranchId.Value &&
                !x.IsDeleted);

        if (branch is null)
            throw new InvalidOperationException("لقەکە نەدۆزرایەوە.");

        if (!branch.IsActive)
            throw new InvalidOperationException("ئەم لقە چالاک نییە.");

        var currency = await context.Currencies
            .FirstOrDefaultAsync(x => x.Id == dto.CurrencyId);

        if (currency is null)
            throw new InvalidOperationException("دراوی حیساب نەدۆزرایەوە.");

        if (!currency.IsActive)
            throw new InvalidOperationException("ئەم دراوە چالاک نییە.");

        // Generate Account Number: AAC-01-100001
        var accountNumber =
            await _numberingService.GetNextCodeAsync(
                accountBranchId.Value,
                NumberingType.Account);

        var account = new Account
        {
            Id = Guid.NewGuid(),

            AccountNumber = accountNumber,
            Name = dto.Name.Trim(),
            Phone = dto.Phone,
            Address = dto.Address,
            Notes = dto.Notes,

            IsCustomer = dto.IsCustomer,
            IsSupplier = dto.IsSupplier,
            IsExpense = dto.IsExpense,
            IsOther = dto.IsOther,

            OpeningBalance = dto.OpeningBalance,
            IsActive = dto.IsActive,

            BranchId = accountBranchId.Value,
            Branch = branch,

            CurrencyId = currency.Id,
            Currency = currency
        };

        context.Accounts.Add(account);

        // Opening Balance Transaction
        var openingTransactionType =
            dto.OpeningBalance < 0
                ? FinancialTransactionType.OpeningBalanceCredit
                : FinancialTransactionType.OpeningBalance;

        var openingTransaction = new FinancialTransaction
        {
            Id = Guid.NewGuid(),

            AccountId = account.Id,
            Account = account,

            OriginalCurrencyId = currency.Id,
            OriginalCurrency = currency,

            OriginalAmount = Math.Abs(dto.OpeningBalance),
            Amount = Math.Abs(dto.OpeningBalance),
            ExchangeRate = 1,

            Type = openingTransactionType,

            ReferenceNumber =
                await _numberingService.GetNextCodeAsync(
                    accountBranchId.Value,
                    NumberingType.AccountOpeningBalance),

            Description = "بڕی سەرەتایی حیساب",
            Date = DateTime.UtcNow
        };

        context.FinancialTransactions.Add(openingTransaction);

        // Save Account and Opening Balance together
        await context.SaveChangesAsync();

        return MapToDto(account);
    }

    // =========================================================
    // UPDATE
    // =========================================================

    public async Task<AccountDto?> UpdateAsync(UpdateAccountDto dto)
    {
        if (dto is null)
            throw new ArgumentNullException(nameof(dto));

        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new InvalidOperationException("ناوی حیساب پێویستە.");

        await _currentBranchContext.InitializeAsync();

        var currentBranchId = _currentBranchContext.BranchId;

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var query = context.Accounts
            .Include(x => x.Branch)
            .Include(x => x.Currency)
            .Where(x => x.Id == dto.Id && !x.IsDeleted)
            .AsQueryable();

        if (currentBranchId.HasValue)
            query = query.Where(x => x.BranchId == currentBranchId.Value);

        var account = await query.FirstOrDefaultAsync();

        if (account is null)
            return null;

        if (dto.BranchId.HasValue &&
            dto.BranchId.Value != account.BranchId)
            throw new UnauthorizedAccessException(
                "ناتوانیت لقەی حیساب بگۆڕیت.");

        account.Name = dto.Name.Trim();
        account.Phone = dto.Phone;
        account.Address = dto.Address;
        account.Notes = dto.Notes;

        account.IsCustomer = dto.IsCustomer;
        account.IsSupplier = dto.IsSupplier;
        account.IsExpense = dto.IsExpense;
        account.IsOther = dto.IsOther;

        account.IsActive = dto.IsActive;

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

        var branchId = _currentBranchContext.BranchId;

        var query = context.Accounts
            .Where(x => x.Id == id && !x.IsDeleted)
            .AsQueryable();

        if (branchId.HasValue)
            query = query.Where(x => x.BranchId == branchId.Value);

        var account = await query.FirstOrDefaultAsync();

        if (account is null)
            return false;

        var hasTransactions =
            await context.FinancialTransactions
                .AnyAsync(x => x.AccountId == id && !x.IsDeleted);

        if (hasTransactions)
            throw new InvalidOperationException(
                "حیسابێک کە مامەڵەی دارایی هەیە ناتوانرێت بسڕدرەوە.");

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

        var branchId = _currentBranchContext.BranchId;

        var accountQuery = context.Accounts
            .AsNoTracking()
            .Include(x => x.Currency)
            .Where(x => x.Id == accountId && !x.IsDeleted)
            .AsQueryable();

        if (branchId.HasValue)
            accountQuery = accountQuery.Where(
                x => x.BranchId == branchId.Value);

        var account = await accountQuery.FirstOrDefaultAsync();

        if (account is null)
            return new List<AccountBalanceDto>();

        var transactions = await context.FinancialTransactions
            .AsNoTracking()
            .Where(x => x.AccountId == accountId && !x.IsDeleted)
            .OrderBy(x => x.Date)
            .ThenBy(x => x.Id)
            .ToListAsync();

        decimal totalIncoming = 0;
        decimal totalOutgoing = 0;

        foreach (var transaction in transactions)
        {
            if (IsIncoming(transaction.Type))
                totalIncoming += transaction.Amount;
            else
                totalOutgoing += transaction.Amount;
        }

        return new List<AccountBalanceDto>
        {
            new AccountBalanceDto
            {
                AccountId = account.Id,
                AccountName = account.Name,

                CurrencyId = account.CurrencyId,
                CurrencyCode = account.Currency?.Code ?? string.Empty,

                TotalIncoming = totalIncoming,
                TotalOutgoing = totalOutgoing,
                Balance = totalIncoming - totalOutgoing
            }
        };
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

        var branchId = _currentBranchContext.BranchId;

        var accountQuery = context.Accounts
            .AsNoTracking()
            .Include(x => x.Currency)
            .Where(x => x.Id == accountId && !x.IsDeleted)
            .AsQueryable();

        if (branchId.HasValue)
            accountQuery = accountQuery.Where(
                x => x.BranchId == branchId.Value);

        var account = await accountQuery.FirstOrDefaultAsync();

        if (account is null)
            return new List<AccountStatementDto>();

        var from = fromDate?.Date;
        var to = toDate?.Date.AddDays(1);

        var query = context.FinancialTransactions
            .AsNoTracking()
            .Include(x => x.OriginalCurrency)
            .Where(x => x.AccountId == accountId && !x.IsDeleted);

        if (to.HasValue)
            query = query.Where(x => x.Date < to.Value);

        var transactions = await query
            .OrderBy(x => x.Date)
            .ThenBy(x => x.Id)
            .ToListAsync();

        var result = new List<AccountStatementDto>();

        decimal balance = 0;
        int rowNumber = 1;

        foreach (var transaction in transactions)
        {
            var incoming = IsIncoming(transaction.Type);

            balance = incoming
                ? balance + transaction.Amount
                : balance - transaction.Amount;

            if (from.HasValue && transaction.Date < from.Value)
                continue;

            if (transactionType.HasValue &&
                transaction.Type != transactionType.Value)
                continue;

            string? userName = null;

            if (!string.IsNullOrWhiteSpace(transaction.CreatedBy))
            {
                userName = await context.Users
                    .Where(u => u.Id.ToString() == transaction.CreatedBy)
                    .Select(u => u.UserName)
                    .FirstOrDefaultAsync();
            }

            result.Add(new AccountStatementDto
            {
                RowNumber = rowNumber++,

                TransactionId = transaction.Id,
                ReferenceNumber = transaction.ReferenceNumber,
                Date = transaction.Date,

                TransactionType = transaction.Type,
                Description = transaction.Description,

                Amount = transaction.Amount,

                OriginalAmount = transaction.OriginalAmount,
                OriginalCurrencyId = transaction.OriginalCurrencyId,
                OriginalCurrencyCode =
                    transaction.OriginalCurrency != null
                        ? transaction.OriginalCurrency.Code
                        : string.Empty,

                ExchangeRate = transaction.ExchangeRate,

                Direction = incoming ? "هات" : "دەرچوو",

                CreatedBy = transaction.CreatedBy,
                UserName = userName,

                Balance = balance,

                CurrencyId = account.CurrencyId,
                CurrencyCode = account.Currency?.Code ?? string.Empty
            });
        }

        return result
            .OrderBy(x => x.Date)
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

        var branchId = _currentBranchContext.BranchId;

        var accountQuery = context.Accounts
            .AsNoTracking()
            .Include(x => x.Currency)
            .Where(x => x.Id == accountId && !x.IsDeleted)
            .AsQueryable();

        if (branchId.HasValue)
            accountQuery = accountQuery.Where(
                x => x.BranchId == branchId.Value);

        var account = await accountQuery.FirstOrDefaultAsync();

        if (account is null)
            return new List<AccountStatementSummaryDto>();

        var from = fromDate?.Date;
        var to = toDate?.Date.AddDays(1);

        var query = context.FinancialTransactions
            .AsNoTracking()
            .Where(x => x.AccountId == accountId && !x.IsDeleted);

        if (to.HasValue)
            query = query.Where(x => x.Date < to.Value);

        var transactions = await query
            .OrderBy(x => x.Date)
            .ThenBy(x => x.Id)
            .ToListAsync();

        decimal openingBalance = 0;
        decimal totalIncoming = 0;
        decimal totalOutgoing = 0;

        foreach (var transaction in transactions)
        {
            var incoming = IsIncoming(transaction.Type);

            if (from.HasValue && transaction.Date < from.Value)
            {
                openingBalance += incoming
                    ? transaction.Amount
                    : -transaction.Amount;

                continue;
            }

            if (transactionType.HasValue &&
                transaction.Type != transactionType.Value)
                continue;

            if (incoming)
                totalIncoming += transaction.Amount;
            else
                totalOutgoing += transaction.Amount;
        }

        var closingBalance =
            openingBalance + totalIncoming - totalOutgoing;

        return new List<AccountStatementSummaryDto>
        {
            new AccountStatementSummaryDto
            {
                CurrencyId = account.CurrencyId,
                CurrencyCode = account.Currency?.Code ?? string.Empty,

                OpeningBalance = openingBalance,
                TotalIncoming = totalIncoming,
                TotalOutgoing = totalOutgoing,
                ClosingBalance = closingBalance
            }
        };
    }

    // =========================================================
    // IS INCOMING
    // =========================================================

    private static bool IsIncoming(FinancialTransactionType type)
    {
        return type switch
        {
            FinancialTransactionType.OpeningBalance => true,
            FinancialTransactionType.OpeningBalanceCredit => false,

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

            _ => false
        };
    }

    // =========================================================
    // MAP ACCOUNT TO DTO
    // =========================================================

    private static AccountDto MapToDto(Account account)
    {
        return new AccountDto
        {
            Id = account.Id,

            AccountNumber = account.AccountNumber,
            Name = account.Name,
            Phone = account.Phone,
            Address = account.Address,
            Notes = account.Notes,

            IsCustomer = account.IsCustomer,
            IsSupplier = account.IsSupplier,
            IsExpense = account.IsExpense,
            IsOther = account.IsOther,

            OpeningBalance = account.OpeningBalance,
            IsActive = account.IsActive,

            BranchId = account.BranchId,
            BranchName = account.Branch?.Name,

            CurrencyId = account.CurrencyId,
            CurrencyCode = account.Currency?.Code,
            CurrencyName = account.Currency?.Name,
            CurrencySymbol = account.Currency?.Symbol,

            CreatedAt = account.CreatedAt,
            UpdatedAt = account.UpdatedAt
        };
    }
}
