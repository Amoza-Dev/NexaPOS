
using NexaPOS.Domain.Enums;

namespace NexaPOS.Application.Interfaces;

public interface INumberingService
{
    Task<int> GetNextNumberAsync(
        Guid branchId,
        NumberingType numberingType,
        CancellationToken cancellationToken = default);

    Task<string> GetNextCodeAsync(
        Guid branchId,
        NumberingType numberingType,
        CancellationToken cancellationToken = default);

    Task<string> GetNextCodeAsync(
        Guid branchId,
        NumberingType numberingType,
        string prefix,
        CancellationToken cancellationToken = default);
}
