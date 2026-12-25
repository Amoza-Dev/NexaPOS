
using NexaPOS.Application.Interfaces;

namespace NexaPOS.Tests;

public sealed class TestCurrentUserService : ICurrentUserService
{
    public string? UserId => "test-user-id";

    public string? UserName => "test-user";

    public Task<string?> GetDefaultCashBoxNameAsync(
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<string?>(null);
    }

    public Task<Guid?> GetDefaultCashBoxIdAsync(
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<Guid?>(null);
    }
}
