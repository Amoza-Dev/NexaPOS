namespace NexaPOS.Application.Interfaces;

public interface IUserBranchService
{
    Task<bool> IsAdminAsync();

    Task<Guid?> GetBranchIdAsync();

    Task<string?> GetBranchNameAsync();

    Task<bool> HasBranchAsync();
}