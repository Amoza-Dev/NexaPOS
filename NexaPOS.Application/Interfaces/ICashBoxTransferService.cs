
using NexaPOS.Application.DTOs.CashBoxTransfer;

namespace NexaPOS.Application.Interfaces
{
    public interface ICashBoxTransferService
    {
        Task<List<CashBoxTransferDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<CashBoxTransferDto?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<CashBoxTransferDto> CreateAsync(
            CreateCashBoxTransferDto dto,
            CancellationToken cancellationToken = default);

        Task<CashBoxTransferDto> UpdateAsync(
            UpdateCashBoxTransferDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            Guid id,
            CancellationToken cancellationToken = default);
    }
}
