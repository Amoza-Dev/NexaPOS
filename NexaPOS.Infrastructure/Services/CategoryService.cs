
using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.Category;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Infrastructure.Services;

public class CategoryService : ICategoryService
{
    private readonly IApplicationDbContext _context;

    public CategoryService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> CreateCategoryAsync(
        CreateCategoryDto request,
        CancellationToken cancellationToken = default)
    {
        var name = request.Name?.Trim();
        var description = request.Description?.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("ناوی پۆلێن پێویستە.");

        if (await ExistsByNameAsync(name, cancellationToken))
            throw new InvalidOperationException(
                "ئەم ناوی پۆلێنە پێشتر تۆمارکراوە.");

        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = string.IsNullOrWhiteSpace(description)
                ? null
                : description,
            IsActive = request.IsActive,
            IsDeleted = false
        };

        _context.Categories.Add(category);

        await _context.SaveChangesAsync(cancellationToken);

        return category.Id;
    }

    public async Task UpdateCategoryAsync(
        Guid id,
        UpdateCategoryDto request,
        CancellationToken cancellationToken = default)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(
                c => c.Id == id && !c.IsDeleted,
                cancellationToken);

        if (category == null)
            throw new KeyNotFoundException("پۆلێن نەدۆزراوەتەوە.");

        var name = request.Name?.Trim();
        var description = request.Description?.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("ناوی پۆلێن پێویستە.");

        var duplicateName = await _context.Categories
            .AnyAsync(
                c => !c.IsDeleted
                     && c.Id != id
                     && c.Name.ToLower() == name.ToLower(),
                cancellationToken);

        if (duplicateName)
            throw new InvalidOperationException(
                "ئەم ناوی پۆلێنە پێشتر بۆ پۆلێنێکی تر تۆمارکراوە.");

        category.Name = name;
        category.Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description;
        category.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteCategoryAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(
                c => c.Id == id && !c.IsDeleted,
                cancellationToken);

        if (category == null)
            throw new KeyNotFoundException("پۆلێن نەدۆزراوەتەوە.");

        var hasProducts = await _context.Products
            .AnyAsync(
                p => p.CategoryId == id && !p.IsDeleted,
                cancellationToken);

        if (hasProducts)
            throw new InvalidOperationException(
                "ئەم پۆلێنە ناتوانرێت بسڕدرێتەوە چونکە بەرهەمی پەیوەندیداری هەیە.");

        _context.Categories.Remove(category);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<CategoryDto>> GetAllCategoriesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Categories
            .Where(c => !c.IsDeleted)
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                IsActive = c.IsActive,
                IsDeleted = c.IsDeleted
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        var normalizedName = name.Trim().ToLower();

        return await _context.Categories
            .AnyAsync(
                c => !c.IsDeleted
                     && c.Name.ToLower() == normalizedName,
                cancellationToken);
    }
}
