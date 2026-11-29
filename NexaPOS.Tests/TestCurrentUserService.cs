
using NexaPOS.Application.Interfaces;

namespace NexaPOS.Tests;

public sealed class TestCurrentUserService : ICurrentUserService
{
    public string? UserId => "test-user-id";

    public string? UserName => "test-user";
}
