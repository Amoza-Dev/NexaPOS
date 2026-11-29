using NexaPOS.Application.DTOs.Authentication;

namespace NexaPOS.Application.Interfaces
{
    public interface ILoginService
    {
        Task<bool> LoginAsync(LoginRequest request);

        Task LogoutAsync();
    }
}