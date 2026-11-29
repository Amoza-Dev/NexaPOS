using NexaPOS.Domain.Entities;

namespace NexaPOS.Application.DTOs.Shifts
{
    public class ShiftsDto
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public string? ManagerName { get; set; }

        public Guid BranchId { get; set; }

        public string? BranchName { get; set; }
    }

    public class CreateShiftDto
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public string? ManagerName { get; set; }

        public Guid BranchId { get; set; }
    }

    public class UpdateShiftDto
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public string? ManagerName { get; set; }

        public Guid BranchId { get; set; }
    }
}
