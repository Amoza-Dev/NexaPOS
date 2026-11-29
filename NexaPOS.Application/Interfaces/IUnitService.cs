using NexaPOS.Application.DTOs.Unit;

namespace NexaPOS.Application.Interfaces;

public interface IUnitService
{
    Task<List<UnitDto>> GetAllUnitsAsync(CancellationToken cancellationToken = default);
    Task<Guid> CreateUnitAsync(CreateUnitDto request, CancellationToken cancellationToken = default);
    Task UpdateUnitAsync(Guid id, UpdateUnitDto request, CancellationToken cancellationToken = default);
    Task DeleteUnitAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
}