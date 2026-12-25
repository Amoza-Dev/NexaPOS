
using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.CashBoxTransfer;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities.CashBoxEntities;
using NexaPOS.Domain.Enums;
using NexaPOS.Infrastructure.Persistence;

namespace NexaPOS.Infrastructure.Services;

public class CashBoxTransferService : ICashBoxTransferService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
    private readonly ICurrentBranchContext _currentBranchContext;
    private readonly INumberingService _numberingService;
    private readonly ICurrencyConversionService _currencyConversionService;

    public CashBoxTransferService(
        IDbContextFactory<ApplicationDbContext> contextFactory,
        ICurrentBranchContext currentBranchContext,
        INumberingService numberingService,
        ICurrencyConversionService currencyConversionService)
    {
        _contextFactory = contextFactory;
        _currentBranchContext = currentBranchContext;
        _numberingService = numberingService;
        _currencyConversionService = currencyConversionService;
    }

    public async Task<List<CashBoxTransferDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var query = context.CashBoxTransfers
            .AsNoTracking()
            .Where(x =>
                !x.IsDeleted &&
                !x.FromCashBox.IsDeleted &&
                !x.ToCashBox.IsDeleted &&
                !x.Currency.IsDeleted);

        var branchId = _currentBranchContext.BranchId;

        if (branchId.HasValue)
        {
            query = query.Where(x =>
                x.FromCashBox.BranchId == branchId.Value &&
                x.ToCashBox.BranchId == branchId.Value);
        }

        return await query
            .OrderByDescending(x => x.TransferDate)
            .ThenByDescending(x => x.CreatedAt)
            .Select(x => new CashBoxTransferDto
            {
                Id = x.Id,
                TransferNumber = x.TransferNumber,

                FromCashBoxId = x.FromCashBoxId,
                FromCashBoxName = x.FromCashBox.Name,

                ToCashBoxId = x.ToCashBoxId,
                ToCashBoxName = x.ToCashBox.Name,

                CurrencyId = x.CurrencyId,
                CurrencyCode = x.Currency.Code,
                FromCurrencyCode = x.FromCashBox.Currency.Code,
                ToCurrencyCode = x.ToCashBox.Currency.Code,

                FromAmount = x.FromAmount,
                ToAmount = x.ToAmount,
                ExchangeRate = x.ExchangeRate,

                TransferDate = x.TransferDate,
                Description = x.Description,
                Note = x.Note
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<CashBoxTransferDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            return null;

        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var query = context.CashBoxTransfers
            .AsNoTracking()
            .Where(x =>
                x.Id == id &&
                !x.IsDeleted &&
                !x.FromCashBox.IsDeleted &&
                !x.ToCashBox.IsDeleted &&
                !x.Currency.IsDeleted);

        var branchId = _currentBranchContext.BranchId;

        if (branchId.HasValue)
        {
            query = query.Where(x =>
                x.FromCashBox.BranchId == branchId.Value &&
                x.ToCashBox.BranchId == branchId.Value);
        }

        return await query
            .Select(x => new CashBoxTransferDto
            {
                Id = x.Id,
                TransferNumber = x.TransferNumber,

                FromCashBoxId = x.FromCashBoxId,
                FromCashBoxName = x.FromCashBox.Name,

                ToCashBoxId = x.ToCashBoxId,
                ToCashBoxName = x.ToCashBox.Name,

                CurrencyId = x.CurrencyId,
                CurrencyCode = x.Currency.Code,
                FromCurrencyCode = x.FromCashBox.Currency.Code,
                ToCurrencyCode = x.ToCashBox.Currency.Code,

                FromAmount = x.FromAmount,
                ToAmount = x.ToAmount,
                ExchangeRate = x.ExchangeRate,

                TransferDate = x.TransferDate,
                Description = x.Description,
                Note = x.Note
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<CashBoxTransferDto> CreateAsync(
        CreateCashBoxTransferDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        ValidateTransfer(
            dto.FromCashBoxId,
            dto.ToCashBoxId,
            dto.FromAmount,
            dto.TransferDate);

        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var branchId = _currentBranchContext.BranchId;

        var fromQuery = context.CashBoxes
            .Include(x => x.Currency)
            .Where(x =>
                x.Id == dto.FromCashBoxId &&
                !x.IsDeleted);

        if (branchId.HasValue)
            fromQuery = fromQuery.Where(x => x.BranchId == branchId.Value);

        var fromCashBox = await fromQuery
            .FirstOrDefaultAsync(cancellationToken);

        if (fromCashBox is null)
            throw new InvalidOperationException(
                "خەزێنەی سەرچاوە نەدۆزرایەوە یان دەستگەیشتنت پێی نییە.");

        var toQuery = context.CashBoxes
            .Include(x => x.Currency)
            .Where(x =>
                x.Id == dto.ToCashBoxId &&
                !x.IsDeleted);

        if (branchId.HasValue)
            toQuery = toQuery.Where(x => x.BranchId == branchId.Value);

        var toCashBox = await toQuery
            .FirstOrDefaultAsync(cancellationToken);

        if (toCashBox is null)
            throw new InvalidOperationException(
                "خەزێنەی مەبەست نەدۆزرایەوە یان دەستگەیشتنت پێی نییە.");

        ValidateCashBoxes(fromCashBox, toCashBox);

        // وەرگرتنی نرخی ئاڵوگۆڕ لە خزمەتگوزاری ناوەندی.
        // ئەم نرخە وەک Snapshot بۆ ئەم گواستنەوەیە پاشەکەوت دەکرێت.
        var exchangeRate = await _currencyConversionService.GetExchangeRateAsync(
            fromCashBox.CurrencyId,
            toCashBox.CurrencyId,
            cancellationToken);

        var toAmount = CalculateDestinationAmount(
            dto.FromAmount,
            exchangeRate,
            toCashBox.Currency.DecimalPlaces);

        if (toAmount <= 0)
            throw new InvalidOperationException(
                "بڕی پارەی گەیشتوو دوای گۆڕینەوە سفرە. بڕی دەرچوو زیاد بکە.");

        var transferNumber =
            await _numberingService.GetNextCodeAsync(
                fromCashBox.BranchId,
                NumberingType.CashBoxTransfer,
                cancellationToken);

        var fromTransactionNumber =
            await _numberingService.GetNextCodeAsync(
                fromCashBox.BranchId,
                NumberingType.CashBoxTransaction,
                cancellationToken);

        var toTransactionNumber =
            await _numberingService.GetNextCodeAsync(
                toCashBox.BranchId,
                NumberingType.CashBoxTransaction,
                cancellationToken);

        var transfer = new CashBoxTransfer
        {
            Id = Guid.NewGuid(),
            FromCashBoxId = fromCashBox.Id,
            ToCashBoxId = toCashBox.Id,
            CurrencyId = fromCashBox.CurrencyId,
            TransferNumber = transferNumber,
            FromAmount = dto.FromAmount,
            ToAmount = toAmount,
            ExchangeRate = exchangeRate,
            TransferDate = dto.TransferDate,
            Description = dto.Description?.Trim(),
            Note = dto.Note?.Trim()
        };

        var transferOut = new CashBoxTransaction
        {
            Id = Guid.NewGuid(),
            CashBoxId = fromCashBox.Id,
            TransactionType = CashBoxTransactionType.TransferOut,
            TransactionNumber = fromTransactionNumber,
            InvoiceNumber = transferNumber,
            Amount = dto.FromAmount,
            TransactionDate = dto.TransferDate,
            Description = "گواستنەوەی پارە بۆ خەزێنەی تر",
            Note = dto.Note?.Trim()
        };

        var transferIn = new CashBoxTransaction
        {
            Id = Guid.NewGuid(),
            CashBoxId = toCashBox.Id,
            TransactionType = CashBoxTransactionType.TransferIn,
            TransactionNumber = toTransactionNumber,
            InvoiceNumber = transferNumber,
            Amount = toAmount,
            OriginalAmount = dto.FromAmount,
            OriginalCurrencyId = fromCashBox.CurrencyId,
            ExchangeRate = exchangeRate,
            TransactionDate = dto.TransferDate,
            Description = "پارە وەرگرتن لە خەزێنەی تر",
            Note = dto.Note?.Trim()
        };

        await using var dbTransaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var balance = await GetBalanceAsync(
                context,
                fromCashBox.Id,
                cancellationToken);

            if (balance < dto.FromAmount)
                throw new InvalidOperationException(
                    "باڵانسی خەزێنەی سەرچاوە بەشی ئەم بڕە پارەیە ناکات.");

            context.CashBoxTransfers.Add(transfer);
            context.CashBoxesTransactions.Add(transferOut);
            context.CashBoxesTransactions.Add(transferIn);

            await context.SaveChangesAsync(cancellationToken);
            await dbTransaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await dbTransaction.RollbackAsync(cancellationToken);
            throw;
        }

        transfer.FromCashBox = fromCashBox;
        transfer.ToCashBox = toCashBox;
        transfer.Currency = fromCashBox.Currency;

        return MapToDto(transfer);
    }

    public async Task<CashBoxTransferDto> UpdateAsync(
        UpdateCashBoxTransferDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (dto.Id == Guid.Empty)
            throw new InvalidOperationException("ناسنامەی گواستنەوە نادروستە.");

        if (dto.FromAmount <= 0 ||
            dto.TransferDate == default)
        {
            throw new InvalidOperationException(
                "زانیارییەکانی گواستنەوە نادروستن.");
        }

        await _currentBranchContext.InitializeAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var branchId = _currentBranchContext.BranchId;

        var query = context.CashBoxTransfers
            .Include(x => x.FromCashBox)
                .ThenInclude(x => x.Currency)
            .Include(x => x.ToCashBox)
                .ThenInclude(x => x.Currency)
            .Include(x => x.Currency)
            .Where(x =>
                x.Id == dto.Id &&
                !x.IsDeleted &&
                !x.FromCashBox.IsDeleted &&
                !x.ToCashBox.IsDeleted);

        if (branchId.HasValue)
        {
            query = query.Where(x =>
                x.FromCashBox.BranchId == branchId.Value &&
                x.ToCashBox.BranchId == branchId.Value);
        }

        var transfer = await query.FirstOrDefaultAsync(cancellationToken);

        if (transfer is null)
            throw new InvalidOperationException(
                "گواستنەوەکە نەدۆزرایەوە یان دەستگەیشتنت پێی نییە.");

        ValidateCashBoxes(transfer.FromCashBox, transfer.ToCashBox);

        // نرخی Snapshot ـی کاتی دروستکردن دەپارێزین.
        // گۆڕینی نرخی ExchangeRate نابێت کاریگەری لە مامەڵەی ڕابردوو هەبێت.
        var toAmount = CalculateDestinationAmount(
            dto.FromAmount,
            transfer.ExchangeRate,
            transfer.ToCashBox.Currency.DecimalPlaces);

        if (toAmount <= 0)
            throw new InvalidOperationException(
                "بڕی پارەی گەیشتوو دوای گۆڕینەوە سفرە. بڕی دەرچوو زیاد بکە.");

        var ledgerEntries = await context.CashBoxesTransactions
            .Where(x =>
                x.InvoiceNumber == transfer.TransferNumber &&
                !x.IsDeleted)
            .ToListAsync(cancellationToken);

        var transferOut = ledgerEntries.FirstOrDefault(x =>
            x.CashBoxId == transfer.FromCashBoxId &&
            x.TransactionType == CashBoxTransactionType.TransferOut);

        var transferIn = ledgerEntries.FirstOrDefault(x =>
            x.CashBoxId == transfer.ToCashBoxId &&
            x.TransactionType == CashBoxTransactionType.TransferIn);

        if (transferOut is null || transferIn is null)
            throw new InvalidOperationException(
                "تۆمارەکانی TransferOut و TransferIn تەواو نین. نوێکردنەوە ڕەتکرایەوە.");

        await using var dbTransaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var sourceBalance = await GetBalanceAsync(
                context,
                transfer.FromCashBoxId,
                cancellationToken);

            var availableSourceBalance =
                sourceBalance + transferOut.Amount;

            if (availableSourceBalance < dto.FromAmount)
                throw new InvalidOperationException(
                    "باڵانسی خەزێنەی سەرچاوە بەشی بڕی نوێی پارە ناکات.");

            var destinationBalance = await GetBalanceAsync(
                context,
                transfer.ToCashBoxId,
                cancellationToken);

            var availableDestinationBalance =
                destinationBalance - transferIn.Amount;

            if (availableDestinationBalance + toAmount < 0)
                throw new InvalidOperationException(
                    "باڵانسی خەزێنەی مەبەست بۆ ئەم گۆڕانکارییە بەس نییە.");

            transfer.FromAmount = dto.FromAmount;
            transfer.ToAmount = toAmount;
            transfer.TransferDate = dto.TransferDate;
            transfer.Description = dto.Description?.Trim();
            transfer.Note = dto.Note?.Trim();

            transferOut.Amount = dto.FromAmount;
            transferOut.TransactionDate = dto.TransferDate;
            transferOut.Description = "گواستنەوەی پارە بۆ خەزێنەی تر";
            transferOut.Note = dto.Note?.Trim();

            transferIn.Amount = toAmount;
            transferIn.OriginalAmount = dto.FromAmount;
            transferIn.OriginalCurrencyId = transfer.CurrencyId;
            transferIn.ExchangeRate = transfer.ExchangeRate;
            transferIn.TransactionDate = dto.TransferDate;
            transferIn.Description = "پارە وەرگرتن لە خەزێنەی تر";
            transferIn.Note = dto.Note?.Trim();

            await context.SaveChangesAsync(cancellationToken);
            await dbTransaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await dbTransaction.RollbackAsync(cancellationToken);
            throw;
        }

        return MapToDto(transfer);
    }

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

        var query = context.CashBoxTransfers
            .Include(x => x.FromCashBox)
            .Include(x => x.ToCashBox)
            .Where(x =>
                x.Id == id &&
                !x.IsDeleted &&
                !x.FromCashBox.IsDeleted &&
                !x.ToCashBox.IsDeleted);

        if (branchId.HasValue)
        {
            query = query.Where(x =>
                x.FromCashBox.BranchId == branchId.Value &&
                x.ToCashBox.BranchId == branchId.Value);
        }

        var transfer = await query.FirstOrDefaultAsync(cancellationToken);

        if (transfer is null)
            return false;

        var ledgerEntries = await context.CashBoxesTransactions
            .Where(x =>
                x.InvoiceNumber == transfer.TransferNumber &&
                !x.IsDeleted)
            .ToListAsync(cancellationToken);

        var transferOut = ledgerEntries.FirstOrDefault(x =>
            x.CashBoxId == transfer.FromCashBoxId &&
            x.TransactionType == CashBoxTransactionType.TransferOut);

        var transferIn = ledgerEntries.FirstOrDefault(x =>
            x.CashBoxId == transfer.ToCashBoxId &&
            x.TransactionType == CashBoxTransactionType.TransferIn);

        if (transferOut is null || transferIn is null)
            throw new InvalidOperationException(
                "تۆمارەکانی TransferOut و TransferIn تەواو نین. سڕینەوە ڕەتکرایەوە.");

        await using var dbTransaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var destinationBalance = await GetBalanceAsync(
                context,
                transfer.ToCashBoxId,
                cancellationToken);

            if (destinationBalance < transferIn.Amount)
                throw new InvalidOperationException(
                    "ناتوانرێت ئەم گواستنەوەیە بسڕدرێتەوە؛ خەزێنەی مەبەست بەشێک لە پارەکەی خەرج کردووە.");

            context.CashBoxTransfers.Remove(transfer);
            context.CashBoxesTransactions.Remove(transferOut);
            context.CashBoxesTransactions.Remove(transferIn);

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

    private static void ValidateTransfer(
        Guid fromCashBoxId,
        Guid toCashBoxId,
        decimal fromAmount,
        DateTime transferDate)
    {
        if (fromCashBoxId == Guid.Empty || toCashBoxId == Guid.Empty)
            throw new InvalidOperationException("هەردوو خەزێنە پێویستن.");

        if (fromCashBoxId == toCashBoxId)
            throw new InvalidOperationException(
                "خەزێنەی سەرچاوە و مەبەست نابێت یەکسان بن.");

        if (fromAmount <= 0)
            throw new InvalidOperationException(
                "بڕی پارە دەبێت لە سفر گەورەتر بێت.");

        if (transferDate == default)
            throw new InvalidOperationException(
                "بەرواری گواستنەوە پێویستە.");
    }

    private static void ValidateCashBoxes(
        CashBox fromCashBox,
        CashBox toCashBox)
    {
        if (fromCashBox.Id == toCashBox.Id)
            throw new InvalidOperationException(
                "ناتوانیت پارە بۆ هەمان خەزێنە بگوازیتەوە.");

        if (!fromCashBox.IsActive || !toCashBox.IsActive)
            throw new InvalidOperationException(
                "هەردوو خەزێنە دەبێت چالاک بن.");

        if (fromCashBox.BranchId != toCashBox.BranchId)
            throw new InvalidOperationException(
                "گواستنەوە تەنها لە نێوان خەزێنەکانی هەمان لق ئەنجام دەدرێت.");

        if (fromCashBox.Currency is null ||
            toCashBox.Currency is null ||
            !fromCashBox.Currency.IsActive ||
            !toCashBox.Currency.IsActive)
        {
            throw new InvalidOperationException(
                "دراوی هەردوو خەزێنە دەبێت چالاک بێت.");
        }
    }

    private static decimal CalculateDestinationAmount(
        decimal fromAmount,
        decimal exchangeRate,
        int destinationDecimalPlaces)
    {
        if (fromAmount <= 0 || exchangeRate <= 0)
            throw new InvalidOperationException(
                "بڕی پارە و نرخی ئاڵوگۆڕ دەبێت لە سفر گەورەتر بن.");

        return Math.Round(
            fromAmount * exchangeRate,
            destinationDecimalPlaces,
            MidpointRounding.AwayFromZero);
    }

    private static async Task<decimal> GetBalanceAsync(
        ApplicationDbContext context,
        Guid cashBoxId,
        CancellationToken cancellationToken)
    {
        var transactions = await context.CashBoxesTransactions
            .AsNoTracking()
            .Where(x =>
                x.CashBoxId == cashBoxId &&
                !x.IsDeleted)
            .Select(x => new
            {
                x.Amount,
                x.TransactionType
            })
            .ToListAsync(cancellationToken);

        decimal balance = 0;

        foreach (var transaction in transactions)
        {
            balance += IsIncoming(transaction.TransactionType)
                ? transaction.Amount
                : -transaction.Amount;
        }

        return balance;
    }

    private static bool IsIncoming(CashBoxTransactionType type)
    {
        return type switch
        {
            CashBoxTransactionType.OpeningBalance => true,
            CashBoxTransactionType.CashIn => true,
            CashBoxTransactionType.Sales => true,
            CashBoxTransactionType.TransferIn => true,
            CashBoxTransactionType.CustomerPayment => true,
            _ => false
        };
    }

    private static CashBoxTransferDto MapToDto(
        CashBoxTransfer transfer)
    {
        return new CashBoxTransferDto
        {
            Id = transfer.Id,
            TransferNumber = transfer.TransferNumber,

            FromCashBoxId = transfer.FromCashBoxId,
            FromCashBoxName = transfer.FromCashBox?.Name ?? string.Empty,

            ToCashBoxId = transfer.ToCashBoxId,
            ToCashBoxName = transfer.ToCashBox?.Name ?? string.Empty,

            CurrencyId = transfer.CurrencyId,
            CurrencyCode = transfer.Currency?.Code ?? string.Empty,
            FromCurrencyCode = transfer.FromCashBox?.Currency?.Code ?? transfer.Currency?.Code ?? string.Empty,
            ToCurrencyCode = transfer.ToCashBox?.Currency?.Code ?? string.Empty,

            FromAmount = transfer.FromAmount,
            ToAmount = transfer.ToAmount,
            ExchangeRate = transfer.ExchangeRate,

            TransferDate = transfer.TransferDate,
            Description = transfer.Description,
            Note = transfer.Note
        };
    }
}
