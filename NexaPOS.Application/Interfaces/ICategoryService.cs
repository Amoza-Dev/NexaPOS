using NexaPOS.Application.DTOs.Category;

namespace NexaPOS.Application.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllCategoriesAsync(CancellationToken cancellationToken = default);
    Task<Guid> CreateCategoryAsync(CreateCategoryDto request, CancellationToken cancellationToken = default);
    Task UpdateCategoryAsync(Guid id, UpdateCategoryDto request, CancellationToken cancellationToken = default);
    Task DeleteCategoryAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
}