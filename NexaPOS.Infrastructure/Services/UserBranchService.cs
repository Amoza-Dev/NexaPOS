using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.Interfaces;
using NexaPOS.Infrastructure.Persistence;

namespace NexaPOS.Infrastructure.Services;

public class UserBranchService : IUserBranchService
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public UserBranchService(
        ICurrentUserService currentUserService,
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _currentUserService = currentUserService;
        _contextFactory = contextFactory;
    }

    // =========================================================
    // CURRENT USER ID
    // =========================================================

    private bool TryGetCurrentUserId(out Guid userId)
    {
        userId = Guid.Empty;

        if (string.IsNullOrWhiteSpace(_currentUserService.UserId))
            return false;

        return Guid.TryParse(
            _currentUserService.UserId,
            out userId);
    }

    // =========================================================
    // IS ADMIN
    // =========================================================

    public async Task<bool> IsAdminAsync()
    {
        if (!TryGetCurrentUserId(out var userId))
            return false;

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var adminRoleId =
            await context.Roles
                .AsNoTracking()
                .Where(x => x.Name == "Admin")
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

        if (adminRoleId == Guid.Empty)
            return false;

        return await context.UserRoles
            .AsNoTracking()
            .AnyAsync(x =>
                x.UserId == userId &&
                x.RoleId == adminRoleId);
    }

    // =========================================================
    // GET CURRENT USER BRANCH ID
    // =========================================================

    public async Task<Guid?> GetBranchIdAsync()
    {
        if (!TryGetCurrentUserId(out var userId))
            return null;

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Users
            .AsNoTracking()
            .Where(x => x.Id == userId)
            .Select(x => x.BranchId)
            .FirstOrDefaultAsync();
    }

    // =========================================================
    // GET CURRENT USER BRANCH NAME
    // =========================================================

    public async Task<string?> GetBranchNameAsync()
    {
        if (!TryGetCurrentUserId(out var userId))
            return null;

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Users
            .AsNoTracking()
            .Where(x =>
                x.Id == userId &&
                x.BranchId != null)
            .Select(x => x.Branch!.Name)
            .FirstOrDefaultAsync();
    }

    // =========================================================
    // HAS BRANCH
    // =========================================================

    public async Task<bool> HasBranchAsync()
    {
        return await GetBranchIdAsync() is not null;
    }
}