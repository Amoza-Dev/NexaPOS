
using NexaPOS.Application.DTOs.CashBox;

namespace NexaPOS.Application.Interfaces;

public interface ICashBoxService
{
    // =========================================================
    // CASHBOX MANAGEMENT
    // =========================================================

    Task<List<CashBoxDto>> GetAllAsync();

    Task<CashBoxDto?> GetByIdAsync(Guid id);

    Task<CashBoxDto> CreateAsync(CreateCashBoxDto dto);

    Task<CashBoxDto?> UpdateAsync(UpdateCashBoxDto dto);

    Task<bool> DeleteAsync(Guid id);

    // =========================================================
    // CASHBOX BALANCE
    // =========================================================

    Task<decimal> GetBalanceAsync(Guid cashBoxId);
}
