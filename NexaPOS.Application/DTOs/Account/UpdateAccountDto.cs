namespace NexaPOS.Application.DTOs.Account;

public class UpdateAccountDto
{
    public Guid Id { get; set; }

    // =========================================================
    // BASIC INFORMATION
    // =========================================================

    public string Name { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public string? Notes { get; set; }

    // =========================================================
    // ACCOUNT TYPE
    // =========================================================

    public bool IsCustomer { get; set; }

    public bool IsSupplier { get; set; }

    public bool IsExpense { get; set; }

    public bool IsOther { get; set; }

    // =========================================================
    // STATUS
    // =========================================================

    public bool IsActive { get; set; }

    // =========================================================
    // BRANCH
    // =========================================================

    public Guid? BranchId { get; set; }
}