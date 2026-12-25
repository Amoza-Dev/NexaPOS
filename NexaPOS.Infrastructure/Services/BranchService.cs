using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.Branch;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities;
using NexaPOS.Infrastructure.Persistence;

namespace NexaPOS.Infrastructure.Services;

public class BranchService : IBranchService
{
    private const int MaxPageSize = 100;

    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
    private readonly IUserBranchService _userBranchService;

    public BranchService(
        IDbContextFactory<ApplicationDbContext> contextFactory,
        IUserBranchService userBranchService)
    {
        _contextFactory = contextFactory;
        _userBranchService = userBranchService;
    }

    // =========================================================
    // ADMIN AUTHORIZATION
    // =========================================================

    private async Task EnsureAdminAsync()
    {
        var isAdmin =
            await _userBranchService.IsAdminAsync();

        if (!isAdmin)
        {
            throw new UnauthorizedAccessException(
                "تەنها بەڕێوەبەر دەتوانێت لقەکان بەڕێوەببات.");
        }
    }

    // =========================================================
    // GET ALL
    // =========================================================

    public async Task<(List<BranchDto> Items, int TotalCount)> GetAllBranchesAsync(
        string? searchTerm = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        await EnsureAdminAsync();

        if (pageNumber < 1)
            pageNumber = 1;

        if (pageSize < 1)
            pageSize = 10;

        pageSize = Math.Min(pageSize, MaxPageSize);

        await using var context =
            await _contextFactory.CreateDbContextAsync(
                cancellationToken);

        var query =
            context.Branches
                .AsNoTracking()
                .Where(b => !b.IsDeleted);

        // -----------------------------------------------------
        // SEARCH
        // -----------------------------------------------------

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var search = searchTerm.Trim();

            query = query.Where(b =>
                b.Name.Contains(search) ||
                b.BranchCode == int.Parse(search) ||
                (b.Address != null &&
                 b.Address.Contains(search)) ||
                (b.Phone != null &&
                 b.Phone.Contains(search)));
        }

        // -----------------------------------------------------
        // TOTAL COUNT
        // -----------------------------------------------------

        var totalCount =
            await query.CountAsync(cancellationToken);

        // -----------------------------------------------------
        // PAGINATION
        // -----------------------------------------------------

        var items =
            await query
                .OrderBy(b => b.BranchCode)
                .ThenBy(b => b.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BranchDto
                {
                    Id = b.Id,
                    Name = b.Name,
                    BranchCode = b.BranchCode,
                    Address = b.Address,
                    Phone = b.Phone,
                    IsActive = b.IsActive
                })
                .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    // =========================================================
    // GET BY ID
    // =========================================================

    public async Task<BranchDto?> GetBranchByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await EnsureAdminAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync(
                cancellationToken);

        return await context.Branches
            .AsNoTracking()
            .Where(b =>
                b.Id == id &&
                !b.IsDeleted)
            .Select(b => new BranchDto
            {
                Id = b.Id,
                Name = b.Name,
                BranchCode = b.BranchCode,  
                Address = b.Address,
                Phone = b.Phone,
                IsActive = b.IsActive
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    // =========================================================
    // CREATE
    // =========================================================

    public async Task<Guid> CreateBranchAsync(
        CreateBranchDto request,
        CancellationToken cancellationToken = default)
    {
        await EnsureAdminAsync();

        if (request is null)
            throw new ArgumentNullException(nameof(request));

        var name =
            request.Name?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException(
                "ناوی لق پێویستە.");
        }

        await using var context =
            await _contextFactory.CreateDbContextAsync(
                cancellationToken);

        var branchExists =
            await context.Branches
                .AnyAsync(
                    b =>
                        b.Name == name &&
                        !b.IsDeleted,
                    cancellationToken);

        if (branchExists)
        {
            throw new InvalidOperationException(
                "لقێک بە هەمان ناو پێشتر هەیە.");
        }

        var maxBranchCode =
            await context.Branches
                .Select(b => (int?)b.BranchCode)
                .MaxAsync(cancellationToken)
                ?? 0;

        var branchCode =
            maxBranchCode + 1;

        var branch = new Branch
        {
            Id = Guid.NewGuid(),

            Name = name,

            BranchCode = branchCode,

            Address =
                string.IsNullOrWhiteSpace(request.Address)
                    ? null
                    : request.Address.Trim(),

            Phone =
                string.IsNullOrWhiteSpace(request.Phone)
                    ? null
                    : request.Phone.Trim(),

            IsActive = request.IsActive
        };

        context.Branches.Add(branch);

        await context.SaveChangesAsync(
            cancellationToken);

        return branch.Id;
    }
    // =========================================================
    // UPDATE
    // =========================================================

    public async Task UpdateBranchAsync(
        Guid id,
        UpdateBranchDto request,
        CancellationToken cancellationToken = default)
    {
        await EnsureAdminAsync();

        if (request is null)
            throw new ArgumentNullException(nameof(request));

        var name =
            request.Name?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException(
                "ناوی لق پێویستە.");
        }

        await using var context =
            await _contextFactory.CreateDbContextAsync(
                cancellationToken);

        // -----------------------------------------------------
        // FIND BRANCH
        // -----------------------------------------------------

        var branch =
            await context.Branches
                .FirstOrDefaultAsync(
                    b =>
                        b.Id == id &&
                        !b.IsDeleted,
                    cancellationToken);

        if (branch is null)
        {
            throw new KeyNotFoundException(
                "ئەم لقەیە نەدۆزرایەوە.");
        }

        // -----------------------------------------------------
        // DUPLICATE NAME
        // -----------------------------------------------------

        var branchExists =
            await context.Branches
                .AnyAsync(
                    b =>
                        b.Id != id &&
                        b.Name == name &&
                        !b.IsDeleted,
                    cancellationToken);

        if (branchExists)
        {
            throw new InvalidOperationException(
                "لقێک بە هەمان ناو پێشتر هەیە.");
        }

        // -----------------------------------------------------
        // UPDATE
        // -----------------------------------------------------

        branch.Name = name;

        branch.Address =
            string.IsNullOrWhiteSpace(request.Address)
                ? null
                : request.Address.Trim();

        branch.Phone =
            string.IsNullOrWhiteSpace(request.Phone)
                ? null
                : request.Phone.Trim();

        branch.IsActive =
            request.IsActive;

        await context.SaveChangesAsync(
            cancellationToken);
    }

    // =========================================================
    // DELETE
    // =========================================================

    public async Task DeleteBranchAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await EnsureAdminAsync();

        await using var context =
            await _contextFactory.CreateDbContextAsync(
                cancellationToken);

        // -----------------------------------------------------
        // FIND BRANCH
        // -----------------------------------------------------

        var branch =
            await context.Branches
                .FirstOrDefaultAsync(
                    b =>
                        b.Id == id &&
                        !b.IsDeleted,
                    cancellationToken);

        if (branch is null)
        {
            throw new KeyNotFoundException(
                "ئەم لقەیە نەدۆزرایەوە.");
        }

        // -----------------------------------------------------
        // CHECK STOREHOUSES
        // -----------------------------------------------------

        var hasStorehouses =
            await context.Storehouses
                .AsNoTracking()
                .AnyAsync(
                    s =>
                        s.BranchId == id &&
                        !s.IsDeleted,
                    cancellationToken);

        if (hasStorehouses)
        {
            throw new InvalidOperationException(
                "ئەم لقەیە کۆگای پەیوەست پێوەیە، ناتوانرێت بسڕدرێتەوە.");
        }

        // -----------------------------------------------------
        // CHECK USERS
        // -----------------------------------------------------

        var hasUsers =
            await context.Users
                .AsNoTracking()
                .AnyAsync(
                    u =>
                        u.BranchId == id,
                    cancellationToken);

        if (hasUsers)
        {
            throw new InvalidOperationException(
                "ئەم لقەیە بەکارهێنەری پەیوەست پێوەیە، ناتوانرێت بسڕدرێتەوە.");
        }

        // -----------------------------------------------------
        // DELETE
        // -----------------------------------------------------

        context.Branches.Remove(branch);

        await context.SaveChangesAsync(
            cancellationToken);
    }

    // =========================================================
    // GET CURRENT USER BRANCH
    // =========================================================

    public async Task<BranchDto?> GetCurrentUserBranchAsync(
        CancellationToken cancellationToken = default)
    {
        var branchId = await _userBranchService.GetBranchIdAsync();

        if (!branchId.HasValue)
            return null;

        await using var context =
            await _contextFactory.CreateDbContextAsync(
                cancellationToken);

        return await context.Branches
            .AsNoTracking()
            .Where(b =>
                b.Id == branchId.Value &&
                !b.IsDeleted)
            .Select(b => new BranchDto
            {
                Id = b.Id,
                Name = b.Name,
                BranchCode = b.BranchCode,
                Address = b.Address,
                Phone = b.Phone,
                IsActive = b.IsActive
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}