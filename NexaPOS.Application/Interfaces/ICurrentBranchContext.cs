namespace NexaPOS.Application.Interfaces;

public interface ICurrentBranchContext
{
    Guid? BranchId { get; }

    bool IsAllBranches { get; } 

    Task InitializeAsync();

    void SetBranch(Guid branchId);

    void ClearBranch();
}

