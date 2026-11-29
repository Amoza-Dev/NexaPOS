using NexaPOS.Application.DTOs.Storehouse;

namespace NexaPOS.Application.Interfaces;

public interface IStorehouseService
{
    Task<(List<StorehouseDto> Items, int TotalCount)> GetAllStorehousesAsync(
        Guid? branchId = null,
        string? searchTerm = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<StorehouseDto?> GetStorehouseByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Guid> CreateStorehouseAsync(
        CreateStorehouseDto request,
        CancellationToken cancellationToken = default);

    Task UpdateStorehouseAsync(
        Guid id,
        UpdateStorehouseDto request,
        CancellationToken cancellationToken = default);

    Task DeleteStorehouseAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<StorehouseDto?> GetDefaultStorehouseAsync(
        Guid? branchId = null,
        CancellationToken cancellationToken = default);
}