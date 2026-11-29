using Microsoft.AspNetCore.Identity;

namespace NexaPOS.Identity;

public class ApplicationRole : IdentityRole<Guid>
{
    public string Description { get; set; } = string.Empty;
}