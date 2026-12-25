
namespace NexaPOS.Application.DTOs.User;

public class UserDto
{
    public Guid Id { get; set; }

    public required string UserName { get; set; }

    public required string FullName { get; set; }

    public string? PhoneNumber { get; set; }

    public bool IsActive { get; set; }

    public Guid? BranchId { get; set; }

    public string? BranchName { get; set; }

    public Guid? DefaultCashBoxId { get; set; }

    public string? DefaultCashBoxName { get; set; }

    public string? RoleName { get; set; }
}
