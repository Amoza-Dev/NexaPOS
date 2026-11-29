using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.Category;
using NexaPOS.Infrastructure.Persistence;
using NexaPOS.Infrastructure.Services;
using NexaPOS.Tests;
using Xunit;

public class CategoryRepositoryTests
{
    private async Task<ApplicationDbContext> GetDbContextAsync()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new ApplicationDbContext(
            options,
            new TestCurrentUserService()); await context.Database.EnsureCreatedAsync();
        return context;
    }

    [Fact]
    public async Task CreateCategoryAsync_Should_Add_Category_Successfully()
    {
        // Arrange
        var context = await GetDbContextAsync();
        var service = new CategoryService(context);

        var dto = new CreateCategoryDto
        {
            Name = "خواردنەوەکان",
            Description = "گشت جۆرە خواردنەوەیەک"
        };

        // Act
        var categoryId = await service.CreateCategoryAsync(dto);

        // Assert
        var categoryInDb = await context.Categories.FindAsync(categoryId);
        Assert.NotNull(categoryInDb);
        Assert.Equal("خواردنەوەکان", categoryInDb.Name);
        Assert.Equal("گشت جۆرە خواردنەوەیەک", categoryInDb.Description);
        Assert.True(categoryInDb.IsActive);
    }

    [Fact]
    public async Task UpdateCategoryAsync_Should_Modify_Category_Details()
    {
        // Arrange
        var context = await GetDbContextAsync();
        var categoryId = Guid.NewGuid();
        context.Categories.Add(new NexaPOS.Domain.Entities.Category { Id = categoryId, Name = "شەکر", Description = "کۆن", IsActive = true });
        await context.SaveChangesAsync();

        var service = new CategoryService(context);
        var updateDto = new UpdateCategoryDto
        {
            Name = "شەکری سپی",
            Description = "نوێ",
            IsActive = true
        };

        // Act
        await service.UpdateCategoryAsync(categoryId, updateDto);

        // Assert
        var updatedCategory = await context.Categories.FindAsync(categoryId);
        Assert.NotNull(updatedCategory);
        Assert.Equal("شەکری سپی", updatedCategory.Name);
        Assert.Equal("نوێ", updatedCategory.Description);
    }
}