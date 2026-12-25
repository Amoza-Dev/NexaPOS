
namespace NexaPOS.Application.DTOs.User;

public class CreateUserDto
{
    public required string UserName { get; set; }

    public required string FullName { get; set; }

    public string? PhoneNumber { get; set; }

    public required string Password { get; set; }

    public required string RoleName { get; set; }

    public Guid? BranchId { get; set; }

    public Guid? DefaultCashBoxId { get; set; }

    public bool IsActive { get; set; } = true;
}
