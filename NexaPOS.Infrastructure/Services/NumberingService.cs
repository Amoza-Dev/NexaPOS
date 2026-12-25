
using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities;
using NexaPOS.Domain.Enums;
using NexaPOS.Infrastructure.Persistence;
using System.Data;
using Microsoft.Data.SqlClient;

namespace NexaPOS.Infrastructure.Services;

public class NumberingService : INumberingService
{
    private const int StartNumber = 100001;

    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public NumberingService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    // =========================================================
    // GET NEXT NUMBER
    // =========================================================


    public async Task<int> GetNextNumberAsync(
        Guid branchId,
        NumberingType numberingType,
        CancellationToken cancellationToken = default)
    {
        if (branchId == Guid.Empty)
            throw new ArgumentException("لق پێویستە.", nameof(branchId));

        if (!Enum.IsDefined(numberingType))
            throw new ArgumentException("جۆری ژمارەسازی نادروستە.", nameof(numberingType));

        const int maxRetries = 5;

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                await using var context =
                    await _contextFactory.CreateDbContextAsync(cancellationToken);

                // Serializable protects both existing rows and missing key ranges.
                await using var transaction =
                    await context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable,
                        cancellationToken);

                var branchExists = await context.Branches.AnyAsync(
                    b => b.Id == branchId &&
                         !b.IsDeleted &&
                         b.IsActive,
                    cancellationToken);

                if (!branchExists)
                    throw new InvalidOperationException(
                        "لقەکە نەدۆزرایەوە یان چالاک نییە.");

                var sequence = await context.NumberingSequences
                    .FirstOrDefaultAsync(
                        x => x.BranchId == branchId &&
                             x.NumberingType == numberingType,
                        cancellationToken);

                if (sequence is null)
                {
                    sequence = new NumberingSequence
                    {
                        Id = Guid.NewGuid(),
                        BranchId = branchId,
                        NumberingType = numberingType,
                        CurrentNumber = StartNumber
                    };

                    context.NumberingSequences.Add(sequence);
                }
                else if (sequence.CurrentNumber < StartNumber)
                {
                    sequence.CurrentNumber = StartNumber;
                }
                else
                {
                    sequence.CurrentNumber++;
                }

                await context.SaveChangesAsync(cancellationToken);

                var result = sequence.CurrentNumber;

                await transaction.CommitAsync(cancellationToken);

                return result;
            }
            catch (SqlException ex) when (
                attempt < maxRetries &&
                (ex.Number == 1205 || ex.Number == 2601 || ex.Number == 2627))
            {
                // 1205: Deadlock
                // 2601 / 2627: Unique constraint conflict

                await Task.Delay(
                    TimeSpan.FromMilliseconds(100 * attempt),
                    cancellationToken);
            }
        }

        throw new InvalidOperationException(
            "نەتوانرا ژمارەی نوێ دروست بکرێت دوای چەندین هەوڵ.");
    }


    // =========================================================
    // GET NEXT CODE - WITHOUT PREFIX
    // =========================================================

    public async Task<string> GetNextCodeAsync(
        Guid branchId,
        NumberingType numberingType,
        CancellationToken cancellationToken = default)
    {
        return await GetNextCodeAsync(
            branchId,
            numberingType,
            string.Empty,
            cancellationToken);
    }

    // =========================================================
    // GET NEXT CODE - WITH PREFIX
    // =========================================================

    public async Task<string> GetNextCodeAsync(
        Guid branchId,
        NumberingType numberingType,
        string prefix,
        CancellationToken cancellationToken = default)
    {
        if (branchId == Guid.Empty)
        {
            throw new ArgumentException(
                "لق پێویستە.",
                nameof(branchId));
        }

        if (!Enum.IsDefined(numberingType))
        {
            throw new ArgumentException(
                "جۆری ژمارەسازی نادروستە.",
                nameof(numberingType));
        }

        await using var context =
            await _contextFactory.CreateDbContextAsync(
                cancellationToken);

        var branchCode =
            await context.Branches
                .AsNoTracking()
                .Where(
                    b =>
                        b.Id == branchId &&
                        !b.IsDeleted &&
                        b.IsActive)
                .Select(b => (int?)b.BranchCode)
                .FirstOrDefaultAsync(
                    cancellationToken);

        if (branchCode is null)
        {
            throw new InvalidOperationException(
                "لقەکە نەدۆزرایەوە یان چالاک نییە.");
        }

        if (branchCode <= 0)
        {
            throw new InvalidOperationException(
                "کۆدی لق نادروستە.");
        }

        var number =
            await GetNextNumberAsync(
                branchId,
                numberingType,
                cancellationToken);

        var branchCodeText =
            branchCode.Value.ToString("D2");

        var numberText =
            number.ToString("D6");

        // Custom prefix overrides the default prefix.
        var code = string.IsNullOrWhiteSpace(prefix)
            ? numberingType switch
            {
                NumberingType.Account =>
                    $"AAC-{branchCodeText}-{numberText}",

                NumberingType.AccountOpeningBalance =>
                    $"OP-{branchCodeText}-{numberText}",

                NumberingType.CashBoxOpeningBalance =>
                    $"CBB-{branchCodeText}-{numberText}",

                NumberingType.CashBoxIn =>
                    $"CBI-{branchCodeText}-{numberText}",

                NumberingType.CashBoxOut =>
                    $"CBO-{branchCodeText}-{numberText}",

                NumberingType.CashBoxTransaction =>
                    $"CBT-{branchCodeText}-{numberText}",

                NumberingType.CashBoxTransfer =>
                    $"CBF-{branchCodeText}-{numberText}",

                _ =>
                    $"{branchCodeText}-{numberText}"
            }
            : $"{prefix.Trim().ToUpperInvariant()}-{branchCodeText}-{numberText}";

        return code;
    }
}
