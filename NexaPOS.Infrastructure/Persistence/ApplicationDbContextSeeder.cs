using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NexaPOS.Identity;

namespace NexaPOS.Infrastructure.Persistence;

public static class ApplicationDbContextSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager)
    {
        // =========================================================
        // 1. Database Migration
        // =========================================================

        if (context.Database.IsRelational())
        {
            await context.Database.MigrateAsync();
        }


        // =========================================================
        // 2. Create Roles
        // =========================================================

        string[] roleNames =
        {
            "Admin",
            "Manager",
            "Accountant",
            "Cashier"
        };


        foreach (var roleName in roleNames)
        {
            if (await roleManager.RoleExistsAsync(roleName))
                continue;

            var role = new ApplicationRole
            {
                Name = roleName,
                Description = $"{roleName} role for NexaPOS system"
            };

            var roleResult =
                await roleManager.CreateAsync(role);

            if (!roleResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    roleResult.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Failed to create role '{roleName}': {errors}");
            }
        }


        // =========================================================
        // 3. Default Admin User
        // =========================================================

        const string adminEmail = "admin@nexapos.com";
        const string adminPassword = "Admin@123";
        const string adminRole = "Admin";


        var user =
            await userManager.FindByEmailAsync(adminEmail);


        // =========================================================
        // 4. Create Admin User if it doesn't exist
        // =========================================================

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "System Administrator",
                EmailConfirmed = true,
                IsActive = true,
                BranchId = null
            };


            var userResult =
                await userManager.CreateAsync(
                    user,
                    adminPassword);

            if (!userResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    userResult.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Failed to create default admin user: {errors}");
            }
        }


        // =========================================================
        // 5. Admin must not belong to a Branch
        // =========================================================

        if (user.BranchId.HasValue)
        {
            user.BranchId = null;

            var updateResult =
                await userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    updateResult.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Failed to remove Branch from admin user: {errors}");
            }
        }


        // =========================================================
        // 6. Make sure Admin has Admin role
        // =========================================================

        if (!await userManager.IsInRoleAsync(user, adminRole))
        {
            var roleResult =
                await userManager.AddToRoleAsync(
                    user,
                    adminRole);

            if (!roleResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    roleResult.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Failed to assign role '{adminRole}' to '{adminEmail}': {errors}");
            }
        }


        // =========================================================
        // 7. Remove old Manager role from Admin
        // =========================================================

        if (await userManager.IsInRoleAsync(user, "Manager"))
        {
            var roleResult =
                await userManager.RemoveFromRoleAsync(
                    user,
                    "Manager");

            if (!roleResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    roleResult.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Failed to remove Manager role from '{adminEmail}': {errors}");
            }
        }
    }
}