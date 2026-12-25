
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.Interfaces;
using NexaPOS.Infrastructure.Persistence;

namespace NexaPOS.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public CurrentUserService(
        IHttpContextAccessor httpContextAccessor,
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _httpContextAccessor = httpContextAccessor;
        _contextFactory = contextFactory;
    }

    public string? UserId =>
        _httpContextAccessor.HttpContext?
            .User
            .FindFirstValue(ClaimTypes.NameIdentifier);

    public string? UserName =>
        _httpContextAccessor.HttpContext?
            .User
            .Identity?
            .Name;

    public async Task<Guid?> GetDefaultCashBoxIdAsync(
        CancellationToken cancellationToken = default)
    {
        // Check current user
        if (!Guid.TryParse(UserId, out var userId))
            return null;

        await using var context =
            await _contextFactory.CreateDbContextAsync(
                cancellationToken);

        // Get current user information
        var user = await context.Users
            .AsNoTracking()
            .Where(x => x.Id == userId && x.IsActive)
            .Select(x => new
            {
                x.DefaultCashBoxId,
                x.BranchId
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (user == null || !user.DefaultCashBoxId.HasValue)
            return null;

        // Find active default cashbox
        var cashBoxQuery = context.CashBoxes
            .AsNoTracking()
            .Where(x =>
                x.Id == user.DefaultCashBoxId.Value &&
                x.IsActive &&
                !x.IsDeleted);

        // Non-admin users must use a cashbox from their branch
        if (user.BranchId.HasValue)
        {
            cashBoxQuery = cashBoxQuery.Where(
                x => x.BranchId == user.BranchId.Value);
        }

        var exists = await cashBoxQuery
            .AnyAsync(cancellationToken);

        return exists
            ? user.DefaultCashBoxId
            : null;
    }

    public async Task<string?> GetDefaultCashBoxNameAsync(
        CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(UserId, out var userId))
            return null;

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var user = await context.Users
            .AsNoTracking()
            .Where(x => x.Id == userId && x.IsActive)
            .Select(x => new
            {
                x.DefaultCashBoxId,
                x.BranchId
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (user?.DefaultCashBoxId == null)
            return null;

        var query = context.CashBoxes
            .AsNoTracking()
            .Where(x =>
                x.Id == user.DefaultCashBoxId.Value &&
                x.IsActive &&
                !x.IsDeleted);

        if (user.BranchId.HasValue)
            query = query.Where(x => x.BranchId == user.BranchId.Value);

        return await query
            .Select(x => x.Name)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
