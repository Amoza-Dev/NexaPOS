using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.Storehouse;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Infrastructure.Services;

public class StorehouseService : IStorehouseService
{
    private const int MaxPageSize = 100;

    private readonly IApplicationDbContext _context;
    private readonly IUserBranchService _userBranchService;
    private readonly ICurrentBranchContext _currentBranchContext;

    public StorehouseService(
        IApplicationDbContext context,
        IUserBranchService userBranchService,
        ICurrentBranchContext currentBranchContext)
    {
        _context = context;
        _userBranchService = userBranchService;
        _currentBranchContext = currentBranchContext;
    }

    // =========================================================
    // Branch Scope
    // =========================================================

    private async Task<Guid?> GetEffectiveBranchIdAsync(
        Guid? requestedBranchId,
        CancellationToken cancellationToken)
    {
        await _currentBranchContext.InitializeAsync();

        var isAdmin =
            await _userBranchService.IsAdminAsync();

        // =====================================================
        // Non-Admin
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
        // Admin + Selected Branch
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

            // Admin cannot work outside
            // the currently selected branch.
            if (requestedBranchId.HasValue &&
                requestedBranchId.Value != currentBranchId.Value)
            {
                throw new UnauthorizedAccessException(
                    "ناتوانیت لە دەرەوەی لقی ئێستا کار بکەیت.");
            }

            return currentBranchId.Value;
        }

        // =====================================================
        // Admin + All Branches
        // =====================================================

        return requestedBranchId;
    }

    // =========================================================
    // Get All
    // =========================================================

    public async Task<(List<StorehouseDto> Items, int TotalCount)> GetAllStorehousesAsync(
        Guid? branchId = null,
        string? searchTerm = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1)
            pageNumber = 1;

        if (pageSize < 1)
            pageSize = 10;

        pageSize = Math.Min(pageSize, MaxPageSize);

        var effectiveBranchId =
            await GetEffectiveBranchIdAsync(
                branchId,
                cancellationToken);

        var query = _context.Storehouses
            .Where(s => !s.IsDeleted);

        // Selected branch → only that branch
        if (effectiveBranchId.HasValue)
        {
            query = query.Where(s =>
                s.BranchId == effectiveBranchId.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var search = searchTerm.Trim();

            query = query.Where(s =>
                s.Name.Contains(search) ||
                (s.Description != null &&
                 s.Description.Contains(search)) ||
                (s.ManagerName != null &&
                 s.ManagerName.Contains(search)));
        }

        var totalCount =
            await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(s => s.Name)
            .ThenBy(s => s.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new StorehouseDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                ManagerName = s.ManagerName,
                IsActive = s.IsActive,
                IsDefault = s.IsDefault,
                BranchId = s.BranchId,
                BranchName = s.Branch != null
                    ? s.Branch.Name
                    : null
            })
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    // =========================================================
    // Get By Id
    // =========================================================

    public async Task<StorehouseDto?> GetStorehouseByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var branchId =
            await GetEffectiveBranchIdAsync(
                null,
                cancellationToken);

        var query = _context.Storehouses
            .Where(s =>
                s.Id == id &&
                !s.IsDeleted);

        // If a branch is selected,
        // only storehouses of that branch are accessible.
        if (branchId.HasValue)
        {
            query = query.Where(s =>
                s.BranchId == branchId.Value);
        }

        return await query
            .Select(s => new StorehouseDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                ManagerName = s.ManagerName,
                IsActive = s.IsActive,
                IsDefault = s.IsDefault,
                BranchId = s.BranchId,
                BranchName = s.Branch != null
                    ? s.Branch.Name
                    : null
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    // =========================================================
    // Create
    // =========================================================

    public async Task<Guid> CreateStorehouseAsync(
        CreateStorehouseDto request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        var name =
            request.Name?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException(
                "ناوی کۆگا پێویستە.");
        }

        var isAdmin =
            await _userBranchService.IsAdminAsync();

        var branchId =
            await GetEffectiveBranchIdAsync(
                request.BranchId,
                cancellationToken);

        // Storehouse must always belong to a branch.
        if (!branchId.HasValue)
        {
            throw new InvalidOperationException(
                "کۆگا دەبێت بە لقێکەوە پەیوەست بێت.");
        }

        // =====================================================
        // Default Storehouse
        // =====================================================

        if (request.IsDefault)
        {
            var existingDefault =
                await _context.Storehouses.AnyAsync(
                    s =>
                        s.BranchId == branchId.Value &&
                        s.IsDefault &&
                        !s.IsDeleted,
                    cancellationToken);

            if (existingDefault)
            {
                throw new InvalidOperationException(
                    "پێشتر کۆگای بنەڕەتی بۆ ئەم لقەیە هەیە.");
            }
        }

        var storehouse = new Storehouse
        {
            Id = Guid.NewGuid(),

            Name = name,

            Description =
                string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim(),

            ManagerName =
                string.IsNullOrWhiteSpace(request.ManagerName)
                    ? null
                    : request.ManagerName.Trim(),

            IsActive = request.IsActive,

            IsDefault = request.IsDefault,

            BranchId = branchId.Value
        };

        _context.Storehouses.Add(storehouse);

        await _context.SaveChangesAsync(
            cancellationToken);

        return storehouse.Id;
    }

    // =========================================================
    // Update
    // =========================================================

    public async Task UpdateStorehouseAsync(
        Guid id,
        UpdateStorehouseDto request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        var isAdmin =
            await _userBranchService.IsAdminAsync();

        var currentBranchId =
            await GetEffectiveBranchIdAsync(
                null,
                cancellationToken);

        var storehouseQuery =
            _context.Storehouses
                .Where(s =>
                    s.Id == id &&
                    !s.IsDeleted);

        // Non-Admin or Admin with selected branch
        // can only access the current branch.
        if (currentBranchId.HasValue)
        {
            storehouseQuery =
                storehouseQuery.Where(s =>
                    s.BranchId == currentBranchId.Value);
        }

        var storehouse =
            await storehouseQuery
                .FirstOrDefaultAsync(
                    cancellationToken);

        if (storehouse == null)
        {
            throw new KeyNotFoundException(
                "ئەم کۆگایە نەدۆزراوەتەوە.");
        }

        var name =
            request.Name?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException(
                "ناوی کۆگا پێویستە.");
        }

        Guid targetBranchId;

        // =====================================================
        // Admin
        // =====================================================

        if (isAdmin)
        {
            if (currentBranchId.HasValue)
            {
                // When Admin selected a branch,
                // storehouse must remain in that branch.
                targetBranchId =
                    currentBranchId.Value;

                if (request.BranchId.HasValue &&
                    request.BranchId.Value != currentBranchId.Value)
                {
                    throw new UnauthorizedAccessException(
                        "ناتوانیت کۆگا بگوازیتەوە بۆ لقێکی تر لە کاتی دیاریکردنی لق.");
                }
            }
            else
            {
                // Admin + All Branches
                if (!request.BranchId.HasValue)
                {
                    throw new InvalidOperationException(
                        "کۆگا دەبێت بە لقێکەوە پەیوەست بێت.");
                }

                targetBranchId =
                    request.BranchId.Value;
            }
        }

        // =====================================================
        // Non-Admin
        // =====================================================

        else
        {
            if (!currentBranchId.HasValue)
            {
                throw new UnauthorizedAccessException(
                    "بەکارهێنەر بە هیچ لقێکەوە پەیوەندی نییە.");
            }

            targetBranchId =
                currentBranchId.Value;

            if (request.BranchId.HasValue &&
                request.BranchId.Value != targetBranchId)
            {
                throw new UnauthorizedAccessException(
                    "ناتوانیت کۆگا بگوازیتەوە بۆ لقێکی تر.");
            }
        }

        // =====================================================
        // Default Storehouse
        // =====================================================

        if (request.IsDefault &&
            (!storehouse.IsDefault ||
             storehouse.BranchId != targetBranchId))
        {
            var existingDefault =
                await _context.Storehouses.AnyAsync(
                    s =>
                        s.BranchId == targetBranchId &&
                        s.IsDefault &&
                        !s.IsDeleted &&
                        s.Id != id,
                    cancellationToken);

            if (existingDefault)
            {
                throw new InvalidOperationException(
                    "پێشتر کۆگای بنەڕەتی بۆ ئەم لقەیە هەیە.");
            }
        }

        storehouse.Name = name;

        storehouse.Description =
            string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim();

        storehouse.ManagerName =
            string.IsNullOrWhiteSpace(request.ManagerName)
                ? null
                : request.ManagerName.Trim();

        storehouse.IsActive =
            request.IsActive;

        storehouse.IsDefault =
            request.IsDefault;

        storehouse.BranchId =
            targetBranchId;

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    // =========================================================
    // Delete
    // =========================================================

    public async Task DeleteStorehouseAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var branchId =
            await GetEffectiveBranchIdAsync(
                null,
                cancellationToken);

        var query = _context.Storehouses
            .Where(s =>
                s.Id == id &&
                !s.IsDeleted);

        // Selected branch → only that branch.
        if (branchId.HasValue)
        {
            query = query.Where(s =>
                s.BranchId == branchId.Value);
        }

        var storehouse =
            await query.FirstOrDefaultAsync(
                cancellationToken);

        if (storehouse == null)
        {
            throw new KeyNotFoundException(
                "ئەم کۆگایە نەدۆزرایەوە.");
        }

        if (storehouse.IsDefault)
        {
            throw new InvalidOperationException(
                "کۆگای بنەڕەتی ناتوانرێت بسڕدرێتەوە.");
        }

        _context.Storehouses.Remove(storehouse);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    // =========================================================
    // Get Default Storehouse
    // =========================================================

    public async Task<StorehouseDto?> GetDefaultStorehouseAsync(
        Guid? branchId = null,
        CancellationToken cancellationToken = default)
    {
        var effectiveBranchId =
            await GetEffectiveBranchIdAsync(
                branchId,
                cancellationToken);

        var query = _context.Storehouses
            .Where(s =>
                !s.IsDeleted &&
                s.IsDefault &&
                s.IsActive);

        if (effectiveBranchId.HasValue)
        {
            query = query.Where(s =>
                s.BranchId == effectiveBranchId.Value);
        }

        return await query
            .Select(s => new StorehouseDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                ManagerName = s.ManagerName,
                IsActive = s.IsActive,
                IsDefault = s.IsDefault,
                BranchId = s.BranchId,
                BranchName = s.Branch != null
                    ? s.Branch.Name
                    : null
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}