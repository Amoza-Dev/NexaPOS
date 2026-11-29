using NexaPOS.Application.DTOs.CashBoxTransaction;

namespace NexaPOS.Application.Interfaces;

public interface ICashBoxTransactionService
{
    Task<List<CashBoxTransactionDto>> GetAllAsync();

    Task<List<CashBoxTransactionDto>> GetByCashBoxIdAsync(
        Guid cashBoxId);

    Task<CashBoxTransactionDto?> GetByIdAsync(Guid id);

    Task<CashBoxTransactionDto?> UpdateAsync(
        UpdateCashBoxTransactionDto dto);
}