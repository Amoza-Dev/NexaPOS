using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.Unit;
using NexaPOS.Infrastructure.Persistence;
using NexaPOS.Infrastructure.Services;
using NexaPOS.Tests;
using Xunit;

public class UnitRepositoryTests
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
    public async Task GetAllUnitsAsync_Should_Return_Active_Units()
    {
        // Arrange
        var context = await GetDbContextAsync();
        context.Units.Add(new NexaPOS.Domain.Entities.Unit { Id = Guid.NewGuid(), Name = "دانە", Symbol = "pcs", IsActive = true });
        await context.SaveChangesAsync();

        var service = new UnitService(context);

        // Act
        var result = await service.GetAllUnitsAsync();

        // Assert
        Assert.Single(result);
        Assert.Equal("دانە", result[0].Name);
        Assert.Equal("pcs", result[0].Symbol);
    }

    [Fact]
    public async Task DeleteUnitAsync_Should_Soft_Delete_Unit()
    {
        // Arrange
        var context = await GetDbContextAsync();
        var unitId = Guid.NewGuid();
        context.Units.Add(new NexaPOS.Domain.Entities.Unit { Id = unitId, Name = "کارتۆن", Symbol = "box", IsActive = true, IsDeleted = false });
        await context.SaveChangesAsync();

        var service = new UnitService(context);

        // Act
        await service.DeleteUnitAsync(unitId);

        // Assert
        var unitInDb = await context.Units.FindAsync(unitId);
        Assert.NotNull(unitInDb);
        Assert.True(unitInDb.IsDeleted);

        // پشکنین کە لە GetAll نایەتەوە
        var activeUnits = await service.GetAllUnitsAsync();
        Assert.Empty(activeUnits);
    }
}