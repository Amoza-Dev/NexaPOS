using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace NexaPOS.Identity;

public static class IdentityServiceExtensions
{
    public static IServiceCollection AddIdentityServices(this IServiceCollection services)
    {
        // لێرەدا تەنها ڕێساکانی پسوورد و تووڵسەکانی Identity دادەنرەین
        // بەستنەوەی AddEntityFrameworkStores<ApplicationDbContext> لە پڕۆژەی Infrastructure یان Web ئەنجام دەدرێت
        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 6;
            options.Password.RequireNonAlphanumeric = false; // گۆڕانی لێرەدا
        })
        .AddDefaultTokenProviders();

        return services;
    }
}