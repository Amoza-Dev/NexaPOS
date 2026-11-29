using Microsoft.EntityFrameworkCore;
using NexaPOS.Domain.Entities;
using NexaPOS.Domain.Enums;
using NexaPOS.Infrastructure.Persistence;
using NexaPOS.Infrastructure.Services;

namespace NexaPOS.Tests;

public class NumberingServiceTests
{
    [Fact]
    public async Task GetNextCodeAsync_FirstNumber_ShouldReturn_01_100000()
    {
        // Arrange
        var branchId = Guid.NewGuid();

        var options =
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(
                    databaseName: Guid.NewGuid().ToString())
                .Options;

        await using (var context =
            new ApplicationDbContext(options, new TestCurrentUserService()))
        {
            context.Branches.Add(
                new Branch
                {
                    Id = branchId,
                    Name = "Test Branch",
                    BranchCode = 1,
                    IsActive = true
                });

            await context.SaveChangesAsync();
        }

        var factory =
            new TestDbContextFactory(options);

        var service =
            new NumberingService(factory);

        // Act
        var result =
            await service.GetNextCodeAsync(
                branchId,
                NumberingType.Account);

        // Assert
        Assert.Equal(
            "01-100000",
            result);
    }
}