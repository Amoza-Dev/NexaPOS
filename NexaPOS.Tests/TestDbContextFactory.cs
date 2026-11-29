
using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.Interfaces;
using NexaPOS.Infrastructure.Persistence;

namespace NexaPOS.Tests;

public class TestDbContextFactory
    : IDbContextFactory<ApplicationDbContext>
{
    private readonly DbContextOptions<ApplicationDbContext> _options;
    private readonly ICurrentUserService _currentUserService;

    public TestDbContextFactory(
        DbContextOptions<ApplicationDbContext> options)
    {
        _options = options;
        _currentUserService = new TestCurrentUserService();
    }

    public ApplicationDbContext CreateDbContext()
    {
        return new ApplicationDbContext(
            _options,
            _currentUserService);
    }

    public Task<ApplicationDbContext> CreateDbContextAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(CreateDbContext());
    }
}
