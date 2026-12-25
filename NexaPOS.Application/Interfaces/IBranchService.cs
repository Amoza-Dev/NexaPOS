using NexaPOS.Application.DTOs.Branch;

namespace NexaPOS.Application.Interfaces;

public interface IBranchService
{
    Task<(List<BranchDto> Items, int TotalCount)> GetAllBranchesAsync(
        string? searchTerm = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<BranchDto?> GetBranchByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Guid> CreateBranchAsync(
        CreateBranchDto request,
        CancellationToken cancellationToken = default);

    Task UpdateBranchAsync(
        Guid id,
        UpdateBranchDto request,
        CancellationToken cancellationToken = default);

    Task DeleteBranchAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<BranchDto?> GetCurrentUserBranchAsync(
    CancellationToken cancellationToken = default);
}