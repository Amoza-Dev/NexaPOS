using NexaPOS.Application.DTOs.CashBoxOutIn;
using NexaPOS.Domain.Enums;

namespace NexaPOS.Application.Interfaces
{
    public interface ICashBoxOutInService
    {
        Task<List<CashBoxOutInDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<(
    List<CashBoxOutInDto> Items,
    int TotalCount,
    decimal TotalCashIn,
    decimal TotalCashOut
)> GetPagedAsync(
    DateOnly? startDate = null,
    DateOnly? endDate = null,
    Guid? cashBoxId = null,
    CashBoxTransactionType? type = null,
    string? searchText = null,
    int page = 1,
    int pageSize = 10,
    CancellationToken cancellationToken = default);

        Task<CashBoxOutInDto?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<CashBoxOutInDto> CreateAsync(
            CreateCashBoxOutInDto dto,
            CancellationToken cancellationToken = default);

        Task<CashBoxOutInDto> UpdateAsync(
            UpdateCashBoxOutInDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            Guid id,
            CancellationToken cancellationToken = default);
    }
}