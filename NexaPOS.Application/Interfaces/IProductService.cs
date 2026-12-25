using NexaPOS.Application.DTOs.Product;

namespace NexaPOS.Application.Interfaces;

public interface IProductService
{
    Task<Guid> CreateProductAsync(
        CreateProductDto request,
        CancellationToken cancellationToken = default);

    Task UpdateProductAsync(
        Guid id,
        UpdateProductDto request,
        CancellationToken cancellationToken = default);

    Task DeleteProductAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<(List<ProductDto> Items, int TotalCount)> GetProductsAsync(
        string? searchTerm = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<ProductDto?> GetProductByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ProductDto?> GetProductByCodeAsync(
        string code,
        Guid? excludeProductId = null,
        CancellationToken cancellationToken = default);

    Task UpdateProductImagePathAsync(
    Guid id,
    string? imagePath,
    CancellationToken cancellationToken = default);
}