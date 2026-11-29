namespace NexaPOS.Application.DTOs.Storehouse;

public class StorehouseDto
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    public string? ManagerName { get; set; }

    public bool IsActive { get; set; }

    public bool IsDefault { get; set; }

    public Guid? BranchId { get; set; }

    public string? BranchName { get; set; }
}

public class CreateStorehouseDto
{
    public required string Name { get; set; }

    public string? Description { get; set; }

    public string? ManagerName { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsDefault { get; set; } = false;

    public Guid? BranchId { get; set; }
}

public class UpdateStorehouseDto
{
    public required string Name { get; set; }

    public string? Description { get; set; }

    public string? ManagerName { get; set; }

    public bool IsActive { get; set; }

    public bool IsDefault { get; set; } = false;

    public Guid? BranchId { get; set; }
}