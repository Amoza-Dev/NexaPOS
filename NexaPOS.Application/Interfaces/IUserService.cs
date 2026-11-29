using NexaPOS.Application.DTOs.User;

namespace NexaPOS.Application.Interfaces;

public interface IUserService
{
    Task<(List<UserDto> Items, int TotalCount)> GetAllAsync(
        string? searchTerm = null,
        Guid? branchId = null,
        string? roleName = null,
        bool? isActive = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<UserDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Guid> CreateAsync(
        CreateUserDto request,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Guid id,
        UpdateUserDto request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task ResetPasswordAsync(
        Guid id,
        string newPassword,
        CancellationToken cancellationToken = default);
}