using Interview.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace Interview.WebApi;

public static class StartupRoleSeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        var roleMgr = sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userMgr = sp.GetRequiredService<UserManager<ApplicationUser>>();

        string[] roles = ["SuperAdmin", "HR", "Interviewer", "Candidate"];
        foreach (var r in roles)
            if (!await roleMgr.RoleExistsAsync(r))
                await roleMgr.CreateAsync(new IdentityRole<Guid>(r));

        var adminEmail = "admin@interview.local";
        var admin = await userMgr.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = "System Admin"
            };
            await userMgr.CreateAsync(admin, "Admin@123");
            await userMgr.AddToRoleAsync(admin, "SuperAdmin");
        }
    }
}
