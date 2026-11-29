using Xunit;
using NexaPOS.Identity;

namespace NexaPOS.Tests;

public class ApplicationUserTests
{
    [Fact]
    public void New_ApplicationUser_Should_Have_Default_IsActive_True()
    {
        // Arrange
        var user = new ApplicationUser
        {
            UserName = "admin",
            FullName = "بەڕێوەبەری سیستەم"
        };

        // Assert
        Assert.True(user.IsActive);
        Assert.Equal("بەڕێوەبەری سیستەم", user.FullName);
    }
}