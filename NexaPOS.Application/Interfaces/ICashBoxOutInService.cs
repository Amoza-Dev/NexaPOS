using NexaPOS.Application.DTOs.CashBoxOutIn;

namespace NexaPOS.Application.Interfaces
{
    public interface ICashBoxOutInService
    {
        Task<List<CashBoxOutInDto>> GetAllAsync(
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