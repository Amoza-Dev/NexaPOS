using NexaPOS.Application.Interfaces;

namespace NexaPOS.Infrastructure.Services;

public class CurrentBranchContext : ICurrentBranchContext
{
    private readonly IUserBranchService _userBranchService;

    private bool _isAdmin;
    private bool _isInitialized;

    public Guid? BranchId { get; private set; }

    public bool IsAllBranches =>
        _isAdmin && BranchId is null;

    public CurrentBranchContext(
        IUserBranchService userBranchService)
    {
        _userBranchService = userBranchService;
    }

    public async Task InitializeAsync()
    {
        if (_isInitialized)
            return;

        _isAdmin =
            await _userBranchService.IsAdminAsync();

        if (_isAdmin)
        {
            // Admin لە سەرەتادا هەموو لقەکان دەبینێت.
            BranchId = null;
        }
        else
        {
            // بەکارهێنەری ئاسایی تەنها لقەی خۆی.
            BranchId =
                await _userBranchService.GetBranchIdAsync();
        }

        _isInitialized = true;
    }

    public void SetBranch(Guid branchId)
    {
        if (!_isAdmin)
            return;

        BranchId = branchId;
    }

    public void ClearBranch()
    {
        if (!_isAdmin)
            return;

        BranchId = null;
    }
}