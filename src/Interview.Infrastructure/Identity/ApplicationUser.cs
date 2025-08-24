using Microsoft.AspNetCore.Identity;

namespace Interview.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string? FullName { get; set; }
}
