using Microsoft.AspNetCore.Identity;
using NexaPOS.Application.DTOs.Authentication;
using NexaPOS.Application.Interfaces;

namespace NexaPOS.Identity;

public class LoginService : ILoginService
{
    private readonly SignInManager<ApplicationUser> _signInManager;

    public LoginService(
        SignInManager<ApplicationUser> signInManager)
    {
        _signInManager = signInManager;
    }

    public async Task<bool> LoginAsync(LoginRequest request)
    {
        var result =
            await _signInManager.PasswordSignInAsync(
                request.UserName,
                request.Password,
                request.RememberMe,
                lockoutOnFailure: false);

        return result.Succeeded;
    }

    public async Task LogoutAsync()
    {
        await _signInManager.SignOutAsync();
    }
}