using NexaPOS.Application.DTOs.ExpenseType;

namespace NexaPOS.Application.Interfaces;

public interface IExpenseTypeService
{
    Task<List<ExpenseTypeDto>> GetAllExpenseTypesAsync(
        CancellationToken cancellationToken = default);

    Task<Guid> CreateExpenseTypeAsync(
        CreateExpenseTypeDto request,
        CancellationToken cancellationToken = default);

    Task UpdateExpenseTypeAsync(
        Guid id,
        UpdateExpenseTypeDto request,
        CancellationToken cancellationToken = default);

    Task DeleteExpenseTypeAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNameAsync(
        string name,
        CancellationToken cancellationToken = default);
}