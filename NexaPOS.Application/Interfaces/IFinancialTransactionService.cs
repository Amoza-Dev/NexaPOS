using NexaPOS.Application.DTOs.FinancialTransaction;

namespace NexaPOS.Application.Interfaces;

public interface IFinancialTransactionService
{
    Task<List<FinancialTransactionDto>> GetAllAsync();

    Task<List<FinancialTransactionDto>> GetByAccountIdAsync(Guid accountId);

    Task<FinancialTransactionDto?> GetByIdAsync(Guid id);

    Task<FinancialTransactionDto> CreateAsync(
        CreateFinancialTransactionDto dto);

    Task<FinancialTransactionDto?> UpdateAsync(
        UpdateFinancialTransactionDto dto);

    Task<bool> ReverseAsync(Guid id);
}

