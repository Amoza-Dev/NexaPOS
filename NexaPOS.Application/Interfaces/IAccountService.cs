using NexaPOS.Application.DTOs.Account;
using NexaPOS.Domain.Enums;

namespace NexaPOS.Application.Interfaces;

public interface IAccountService
{
    Task<List<AccountDto>> GetAllAsync();

    Task<AccountDto?> GetByIdAsync(Guid id);

    Task<AccountDto> CreateAsync(CreateAccountDto dto);

    Task<AccountDto?> UpdateAsync(UpdateAccountDto dto);

    Task<bool> DeleteAsync(Guid id);

    Task<List<AccountBalanceDto>> GetBalancesAsync(
        Guid accountId);

    Task<List<AccountStatementDto>> GetStatementAsync(
        Guid accountId,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        FinancialTransactionType? transactionType = null);

    Task<List<AccountStatementSummaryDto>> GetStatementSummariesAsync(
        Guid accountId,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        FinancialTransactionType? transactionType = null);
}