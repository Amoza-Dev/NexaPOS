namespace NexaPOS.Application.Interfaces;

public interface ICurrentUserService
{
    string? UserId { get; }

    string? UserName { get; }

    Task<Guid?> GetDefaultCashBoxIdAsync(
        CancellationToken cancellationToken = default);

    Task<string?> GetDefaultCashBoxNameAsync(
    CancellationToken cancellationToken = default);
}

