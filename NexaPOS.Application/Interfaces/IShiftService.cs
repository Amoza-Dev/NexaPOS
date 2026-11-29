using NexaPOS.Application.DTOs.Shifts;

namespace NexaPOS.Application.Interfaces;

public interface IShiftService
{
    Task<(List<ShiftsDto> Items, int TotalCount)> GetAllShiftsAsync(
        Guid? branchId = null,
        string? searchTerm = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<ShiftsDto?> GetShiftByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Guid> CreateShiftAsync(
        CreateShiftDto request,
        CancellationToken cancellationToken = default);

    Task UpdateShiftAsync(
        Guid id,
        UpdateShiftDto request,
        CancellationToken cancellationToken = default);

    Task DeleteShiftAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}