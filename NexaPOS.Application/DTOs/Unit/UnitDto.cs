namespace NexaPOS.Application.DTOs.Unit;

public class UnitDto
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Symbol { get; set; } // بۆ نموونە: دانە، kg
    public bool IsActive { get; set; }
}

public class CreateUnitDto
{
    public required string Name { get; set; }
    public required string Symbol { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateUnitDto
{
    public required string Name { get; set; }
    public required string Symbol { get; set; }
    public bool IsActive { get; set; }
}