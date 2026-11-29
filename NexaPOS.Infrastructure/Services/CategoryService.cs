using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.Category;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NexaPOS.Infrastructure.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IApplicationDbContext _context;
        public CategoryService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> CreateCategoryAsync(CreateCategoryDto request, CancellationToken cancellationToken = default)
        {
            // پشکنینی دووبارە نەبوونەوەی ناو
            if (await ExistsByNameAsync(request.Name, cancellationToken))
            {
                throw new InvalidOperationException("ئەم ناوی پۆلێنە پێشتر تۆمارکراوە.");
            }

            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                IsActive = true
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync(cancellationToken);

            return category.Id;
        }

        public async Task DeleteCategoryAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var category = await _context.Categories.FindAsync(
                new object[] { id },
                cancellationToken);

            if (category == null)
                throw new KeyNotFoundException(
                    "پۆلێن نەدۆزراوەتەوە");

            var hasProducts = await _context.Products
                .AnyAsync(
                    p => p.CategoryId == id && !p.IsDeleted,
                    cancellationToken);

            if (hasProducts)
            {
                throw new InvalidOperationException(
                    "ئەم پۆلێنە ناتوانرێت بسڕدرێتەوە چونکە بەرهەمێکی پەیوەندیداری هەیە.");
            }

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<CategoryDto>> GetAllCategoriesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Categories
                        .Where(c => !c.IsDeleted)
                        .Select(c => new CategoryDto
                        {
                            Id = c.Id,
                            Name = c.Name,
                            Description = c.Description,
                            IsActive = c.IsActive
                        })
                        .ToListAsync(cancellationToken);
        }

        public async Task UpdateCategoryAsync(Guid id, UpdateCategoryDto request, CancellationToken cancellationToken = default)
        {
            var category = await _context.Categories.FindAsync(new object[] { id }, cancellationToken);
            if (category == null) throw new KeyNotFoundException("پۆلێن نەدۆزراوەتەوە");

            // پشکنین ئەگەر ناوەکە گۆڕدرا و پێشتر هەبوو لە پۆلێنێکی تردا
            if (category.Name.ToLower() != request.Name.ToLower() && await ExistsByNameAsync(request.Name, cancellationToken))
            {
                throw new InvalidOperationException("ئەم ناوی پۆلێنە پێشتر بۆ پۆلێنێکی تر تۆمارکراوە.");
            }

            category.Name = request.Name;
            category.Description = request.Description;
            category.IsActive = request.IsActive;

            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return await _context.Categories
                .AnyAsync(c => !c.IsDeleted && c.Name.ToLower() == name.ToLower(), cancellationToken);
        }
    }
}