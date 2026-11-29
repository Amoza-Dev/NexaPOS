using Microsoft.EntityFrameworkCore;
using NexaPOS.Domain.Entities;
using NexaPOS.Infrastructure.Persistence;
using Xunit;

namespace NexaPOS.Tests;

public class ProductRepositoryTests
{
    [Fact]
    public async Task Can_Add_Product_With_Unit_To_Database()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(
                databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options, new TestCurrentUserService());

        var categoryId = Guid.NewGuid();
        var unitId = Guid.NewGuid();
        var productId = Guid.NewGuid();

        var category = new Category
        {
            Id = categoryId,
            Name = "خواردن"
        };

        var unit = new Unit
        {
            Id = unitId,
            Name = "دانە",
            Symbol = "دانە"
        };

        var product = new Product
        {
            Id = productId,
            Name = "شەربەتی پرتەقاڵ",
            CategoryId = categoryId,
            MinimumStock = 10,
            IsActive = true
        };

        var productUnit = new ProductUnit
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            UnitId = unitId,
            ConversionFactor = 1,
            IsBaseUnit = true,
            CostPrice = 750,
            SellingPrice = 1000
        };

        // Act
        context.Categories.Add(category);
        context.Units.Add(unit);
        context.Products.Add(product);
        context.ProductUnits.Add(productUnit);

        await context.SaveChangesAsync();

        // Assert
        var savedProduct = await context.Products
            .Include(p => p.ProductUnits)
            .FirstOrDefaultAsync(p => p.Id == productId);

        Assert.NotNull(savedProduct);

        Assert.Equal(
            "شەربەتی پرتەقاڵ",
            savedProduct.Name);

        Assert.Equal(
            categoryId,
            savedProduct.CategoryId);

        var savedUnit = savedProduct.ProductUnits
            .FirstOrDefault();

        Assert.NotNull(savedUnit);

        Assert.Equal(
            unitId,
            savedUnit.UnitId);

        Assert.True(
            savedUnit.IsBaseUnit);

        Assert.Equal(
            1,
            savedUnit.ConversionFactor);

        Assert.Equal(
            750,
            savedUnit.CostPrice);

        Assert.Equal(
            1000,
            savedUnit.SellingPrice);
    }
}