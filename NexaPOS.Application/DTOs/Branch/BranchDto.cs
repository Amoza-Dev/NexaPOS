namespace NexaPOS.Application.DTOs.Branch;

public class BranchDto
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public int BranchCode { get; set; } 

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public bool IsActive { get; set; }
}

public class CreateBranchDto
{
    public required string Name { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateBranchDto
{
    public required string Name { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public bool IsActive { get; set; } = true;
}