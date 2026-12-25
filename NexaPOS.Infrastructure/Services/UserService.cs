
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.User;
using NexaPOS.Application.Interfaces;
using NexaPOS.Identity;

namespace NexaPOS.Infrastructure.Services;

public class UserService : IUserService
{
    private const int MaxPageSize = 100;

    private static readonly string[] SupportedRoles =
    {
        "Admin",
        "Manager",
        "Accountant",
        "Cashier"
    };

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IApplicationDbContext _context;
    private readonly IUserBranchService _userBranchService;

    public UserService(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IApplicationDbContext context,
        IUserBranchService userBranchService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
        _userBranchService = userBranchService;
    }

    // =========================================================
    // Get All
    // =========================================================

    public async Task<(List<UserDto> Items, int TotalCount)> GetAllAsync(
        string? searchTerm = null,
        Guid? branchId = null,
        string? roleName = null,
        bool? isActive = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1)
            pageNumber = 1;

        if (pageSize < 1)
            pageSize = 10;

        pageSize = Math.Min(pageSize, MaxPageSize);

        var query = _userManager.Users
            .AsNoTracking();

        var isAdmin = await _userBranchService.IsAdminAsync();

        if (!isAdmin)
        {
            var currentBranchId =
                await _userBranchService.GetBranchIdAsync();

            if (!currentBranchId.HasValue)
                return (new List<UserDto>(), 0);

            query = query.Where(x =>
                x.BranchId == currentBranchId.Value);
        }

        // Search
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var search = searchTerm.Trim();

            query = query.Where(x =>
                (x.UserName != null &&
                 x.UserName.Contains(search)) ||
                x.FullName.Contains(search) ||
                (x.PhoneNumber != null &&
                 x.PhoneNumber.Contains(search)));
        }

        // Branch
        if (branchId.HasValue)
        {
            query = query.Where(x =>
                x.BranchId == branchId.Value);
        }

        // Active
        if (isActive.HasValue)
        {
            query = query.Where(x =>
                x.IsActive == isActive.Value);
        }

        // Role Filter
        if (!string.IsNullOrWhiteSpace(roleName))
        {
            var role = await _roleManager.FindByNameAsync(
                roleName.Trim());

            if (role == null)
                return (new List<UserDto>(), 0);

            var usersInRole =
                await _userManager.GetUsersInRoleAsync(
                    role.Name!);

            var userIds = usersInRole
                .Select(x => x.Id)
                .ToList();

            query = query.Where(x =>
                userIds.Contains(x.Id));
        }

        var totalCount =
            await query.CountAsync(cancellationToken);

        var users = await query
            .OrderBy(x => x.FullName)
            .ThenBy(x => x.UserName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new UserDto
            {
                Id = x.Id,
                UserName = x.UserName ?? string.Empty,
                FullName = x.FullName,
                PhoneNumber = x.PhoneNumber,
                IsActive = x.IsActive,
                BranchId = x.BranchId,

                BranchName = x.Branch != null
                    ? x.Branch.Name
                    : null,

                DefaultCashBoxId = x.DefaultCashBoxId,

                DefaultCashBoxName = x.DefaultCashBox != null
                    ? x.DefaultCashBox.Name
                    : null
            })
            .ToListAsync(cancellationToken);

        foreach (var user in users)
        {
            var identityUser =
                await _userManager.FindByIdAsync(
                    user.Id.ToString());

            if (identityUser == null)
                continue;

            var roles =
                await _userManager.GetRolesAsync(identityUser);

            user.RoleName = roles.FirstOrDefault();
        }

        return (users, totalCount);
    }

    // =========================================================
    // Get By Id
    // =========================================================

    public async Task<UserDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.Users
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new UserDto
            {
                Id = x.Id,
                UserName = x.UserName ?? string.Empty,
                FullName = x.FullName,
                PhoneNumber = x.PhoneNumber,
                IsActive = x.IsActive,
                BranchId = x.BranchId,

                BranchName = x.Branch != null
                    ? x.Branch.Name
                    : null,

                DefaultCashBoxId = x.DefaultCashBoxId,

                DefaultCashBoxName = x.DefaultCashBox != null
                    ? x.DefaultCashBox.Name
                    : null
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (user == null)
            return null;

        var identityUser =
            await _userManager.FindByIdAsync(
                id.ToString());

        if (identityUser != null)
        {
            var roles =
                await _userManager.GetRolesAsync(identityUser);

            user.RoleName = roles.FirstOrDefault();
        }

        return user;
    }

    // =========================================================
    // Create
    // =========================================================

    public async Task<Guid> CreateAsync(
        CreateUserDto request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        var userName =
            request.UserName?.Trim() ?? string.Empty;

        var fullName =
            request.FullName?.Trim() ?? string.Empty;

        var roleName =
            request.RoleName?.Trim() ?? string.Empty;

        var password =
            request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(userName))
            throw new InvalidOperationException(
                "ناوی بەکارهێنەر پێویستە.");

        if (string.IsNullOrWhiteSpace(fullName))
            throw new InvalidOperationException(
                "ناوی تەواوی بەکارهێنەر پێویستە.");

        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException(
                "وشەی نهێنی پێویستە.");

        ValidateRole(roleName);

        await ValidateBranchAsync(
            roleName,
            request.BranchId,
            cancellationToken);

        var isAdmin = IsRole(roleName, "Admin");

        var defaultCashBoxId =
            await ValidateDefaultCashBoxAsync(
                roleName,
                request.DefaultCashBoxId,
                isAdmin ? null : request.BranchId,
                cancellationToken);

        var existingUser =
            await _userManager.FindByNameAsync(userName);

        if (existingUser != null)
            throw new InvalidOperationException(
                "ئەم ناوی بەکارهێنەرە پێشتر بەکارهاتووە.");

        var roleExists =
            await _roleManager.RoleExistsAsync(roleName);

        if (!roleExists)
            throw new InvalidOperationException(
                "ئەم ڕۆڵە لە سیستەمدا بوونی نییە.");

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = userName,
            FullName = fullName,

            PhoneNumber =
                string.IsNullOrWhiteSpace(request.PhoneNumber)
                    ? null
                    : request.PhoneNumber.Trim(),

            IsActive = request.IsActive,

            BranchId = isAdmin
                ? null
                : request.BranchId,

            DefaultCashBoxId = defaultCashBoxId
        };

        var createResult =
            await _userManager.CreateAsync(user, password);

        if (!createResult.Succeeded)
            throw new InvalidOperationException(
                BuildIdentityErrorMessage(createResult));

        var roleResult =
            await _userManager.AddToRoleAsync(user, roleName);

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            throw new InvalidOperationException(
                BuildIdentityErrorMessage(roleResult));
        }

        return user.Id;
    }

    // =========================================================
    // Update
    // =========================================================

    public async Task UpdateAsync(
        Guid id,
        UpdateUserDto request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        var user =
            await _userManager.FindByIdAsync(id.ToString());

        if (user == null)
            throw new KeyNotFoundException(
                "بەکارهێنەر نەدۆزرایەوە.");

        var userName =
            request.UserName?.Trim() ?? string.Empty;

        var fullName =
            request.FullName?.Trim() ?? string.Empty;

        var roleName =
            request.RoleName?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(userName))
            throw new InvalidOperationException(
                "ناوی بەکارهێنەر پێویستە.");

        if (string.IsNullOrWhiteSpace(fullName))
            throw new InvalidOperationException(
                "ناوی تەواوی بەکارهێنەر پێویستە.");

        ValidateRole(roleName);

        await ValidateBranchAsync(
            roleName,
            request.BranchId,
            cancellationToken);

        var isAdmin = IsRole(roleName, "Admin");

        var defaultCashBoxId =
            await ValidateDefaultCashBoxAsync(
                roleName,
                request.DefaultCashBoxId,
                isAdmin ? null : request.BranchId,
                cancellationToken);

        var existingUser =
            await _userManager.FindByNameAsync(userName);

        if (existingUser != null &&
            existingUser.Id != user.Id)
        {
            throw new InvalidOperationException(
                "ئەم ناوی بەکارهێنەرە پێشتر بەکارهاتووە.");
        }

        var roleExists =
            await _roleManager.RoleExistsAsync(roleName);

        if (!roleExists)
            throw new InvalidOperationException(
                "ئەم ڕۆڵە لە سیستەمدا بوونی نییە.");

        // Username
        if (!string.Equals(
                user.UserName,
                userName,
                StringComparison.Ordinal))
        {
            var result =
                await _userManager.SetUserNameAsync(
                    user,
                    userName);

            if (!result.Succeeded)
                throw new InvalidOperationException(
                    BuildIdentityErrorMessage(result));
        }

        // Basic Information
        user.FullName = fullName;

        user.PhoneNumber =
            string.IsNullOrWhiteSpace(request.PhoneNumber)
                ? null
                : request.PhoneNumber.Trim();

        user.IsActive = request.IsActive;

        user.BranchId = isAdmin
            ? null
            : request.BranchId;

        user.DefaultCashBoxId = defaultCashBoxId;

        var updateResult =
            await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
            throw new InvalidOperationException(
                BuildIdentityErrorMessage(updateResult));

        // Role
        var currentRoles =
            await _userManager.GetRolesAsync(user);

        var currentRole =
            currentRoles.FirstOrDefault();

        if (!string.Equals(
                currentRole,
                roleName,
                StringComparison.OrdinalIgnoreCase))
        {
            if (currentRoles.Count > 0)
            {
                var removeResult =
                    await _userManager.RemoveFromRolesAsync(
                        user,
                        currentRoles);

                if (!removeResult.Succeeded)
                    throw new InvalidOperationException(
                        BuildIdentityErrorMessage(removeResult));
            }

            var addResult =
                await _userManager.AddToRoleAsync(
                    user,
                    roleName);

            if (!addResult.Succeeded)
                throw new InvalidOperationException(
                    BuildIdentityErrorMessage(addResult));
        }
    }

    // =========================================================
    // Delete
    // =========================================================

    public async Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var user =
            await _userManager.FindByIdAsync(id.ToString());

        if (user == null)
            throw new KeyNotFoundException(
                "بەکارهێنەر نەدۆزرایەوە.");

        var result =
            await _userManager.DeleteAsync(user);

        if (!result.Succeeded)
            throw new InvalidOperationException(
                BuildIdentityErrorMessage(result));
    }

    // =========================================================
    // Reset Password
    // =========================================================

    public async Task ResetPasswordAsync(
        Guid id,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(newPassword))
            throw new InvalidOperationException(
                "وشەی نهێنی نوێ پێویستە.");

        var user =
            await _userManager.FindByIdAsync(id.ToString());

        if (user == null)
            throw new KeyNotFoundException(
                "بەکارهێنەر نەدۆزرایەوە.");

        var token =
            await _userManager.GeneratePasswordResetTokenAsync(user);

        var result =
            await _userManager.ResetPasswordAsync(
                user,
                token,
                newPassword);

        if (!result.Succeeded)
            throw new InvalidOperationException(
                BuildIdentityErrorMessage(result));
    }

    // =========================================================
    // Validate Default CashBox
    // =========================================================


    private async Task<Guid?> ValidateDefaultCashBoxAsync(
        string roleName,
        Guid? defaultCashBoxId,
        Guid? branchId,
        CancellationToken cancellationToken)
    {
        var isCashier = IsRole(roleName, "Cashier");

        // تەنها Cashier پێویستی بە خەزێنەی بنەڕەتی هەیە.
        if (isCashier && !defaultCashBoxId.HasValue)
        {
            throw new InvalidOperationException(
                "بۆ بەکارهێنەری Cashier دیاریکردنی خەزێنەی بنەڕەتی پێویستە.");
        }

        // ئەگەر خەزێنە هەڵنەبژێردراوە، null بگەڕێنەوە.
        if (!defaultCashBoxId.HasValue)
            return null;

        // Cashier دەبێت بە لقێکەوە پەیوەست بێت.
        if (isCashier && !branchId.HasValue)
        {
            throw new InvalidOperationException(
                "بەکارهێنەری Cashier دەبێت بە لقێکەوە پەیوەست بێت.");
        }

        // خەزێنەکە دەبێت چالاک بێت و سەر بە لقەکە بێت.
        // بۆ Admin کە branchId ـی نییە، هەر خەزێنەیەکی چالاک ڕێگەپێدراوە.
        var cashBoxQuery = _context.CashBoxes
            .Where(x =>
                x.Id == defaultCashBoxId.Value &&
                x.IsActive &&
                !x.IsDeleted);

        if (branchId.HasValue)
        {
            cashBoxQuery = cashBoxQuery.Where(
                x => x.BranchId == branchId.Value);
        }

        var cashBoxExists = await cashBoxQuery
            .AnyAsync(cancellationToken);

        if (!cashBoxExists)
        {
            throw new InvalidOperationException(
                "خەزێنەی هەڵبژێردراو نەدۆزرایەوە، چالاک نییە، یان سەر بە لقی بەکارهێنەر نییە.");
        }

        return defaultCashBoxId;
    }


    // =========================================================
    // Validate Role
    // =========================================================

    private static void ValidateRole(string roleName)
    {
        var valid = SupportedRoles.Any(x =>
            string.Equals(
                x,
                roleName,
                StringComparison.OrdinalIgnoreCase));

        if (!valid)
            throw new InvalidOperationException(
                "ڕۆڵی بەکارهێنەر نادروستە.");
    }

    private static bool IsRole(
        string roleName,
        string expectedRole)
    {
        return string.Equals(
            roleName,
            expectedRole,
            StringComparison.OrdinalIgnoreCase);
    }

    // =========================================================
    // Validate Branch
    // =========================================================

    private async Task ValidateBranchAsync(
        string roleName,
        Guid? branchId,
        CancellationToken cancellationToken)
    {
        var isAdmin = IsRole(roleName, "Admin");

        if (isAdmin)
            return;

        if (!branchId.HasValue)
        {
            throw new InvalidOperationException(
                "بەکارهێنەری ئەم ڕۆڵە دەبێت بە لقێکەوە پەیوەست بێت.");
        }

        var branchExists =
            await _context.Branches.AnyAsync(
                x =>
                    x.Id == branchId.Value &&
                    x.IsActive &&
                    !x.IsDeleted,
                cancellationToken);

        if (!branchExists)
        {
            throw new InvalidOperationException(
                "لقەکە نەدۆزرایەوە یان چالاک نییە.");
        }
    }

    // =========================================================
    // Identity Error
    // =========================================================

    private static string BuildIdentityErrorMessage(
        IdentityResult result)
    {
        var errors = result.Errors
            .Select(x => x.Description)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();

        if (errors.Count == 0)
            return "کردارەکە سەرکەوتوو نەبوو.";

        return string.Join(" ", errors);
    }
}
