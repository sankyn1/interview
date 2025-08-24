using Interview.Domain.Entities;
using Interview.Infrastructure.Identity;
using Interview.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Interview.Infrastructure.Persistence.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(InterviewDbContext db,
        RoleManager<IdentityRole<Guid>> roleMgr,
        UserManager<ApplicationUser> userMgr,
        ISecretCrypto _crypto,
        CancellationToken ct = default)
    {
        // Roles
        string[] roles = ["SuperAdmin", "HR", "Interviewer", "Candidate"];
        foreach (var r in roles)
            if (!await roleMgr.RoleExistsAsync(r))
                await roleMgr.CreateAsync(new IdentityRole<Guid>(r));

        // Users
        async Task<ApplicationUser> EnsureUser(string email, string fullName, string password, params string[] addRoles)
        {
            var u = await userMgr.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
            if (u is null)
            {
                u = new ApplicationUser
                {
                    Id = Guid.NewGuid(),
                    Email = email,
                    UserName = email,
                    EmailConfirmed = true,
                    FullName = fullName
                };
                await userMgr.CreateAsync(u, password);
                foreach (var role in addRoles) await userMgr.AddToRoleAsync(u, role);
            }
            return u;
        }

        await EnsureUser("admin@interview.local", "System Admin", "Admin@123", "SuperAdmin");
        await EnsureUser("hr1@interview.local", "HR One", "Hr@12345", "HR");
        await EnsureUser("hr2@interview.local", "HR Two", "Hr@12345", "HR");
        await EnsureUser("int1@interview.local", "Interviewer One", "Int@12345", "Interviewer");
        await EnsureUser("int2@interview.local", "Interviewer Two", "Int@12345", "Interviewer");

        // Questions (seed if table is empty)
        if (!await db.Questions.AnyAsync(ct))
        {
            var now = DateTime.UtcNow;
            var items = new List<Question>();
            void Add(string tech, Difficulty d, string t, string a, bool active = true)
            {
                items.Add(new Question
                {
                    Id = Guid.NewGuid(),
                    Technology = tech,
                    Difficulty = d,
                    Text = t,
                    Answer = a,
                    IsActive = active,
                    CreatedUtc = now.AddMinutes(-items.Count)
                });
            }

            // .NET
            Add(".NET", Difficulty.Easy, "What is dependency injection in ASP.NET Core?",
                "Providing dependencies to classes via constructors or setters using the built-in DI container.");
            Add(".NET", Difficulty.Medium, "Explain middleware and the request pipeline.",
                "Middleware are components that inspect/modify requests/responses in a pipeline.");
            Add(".NET", Difficulty.Hard, "When would you use Minimal APIs vs Controllers?",
                "Minimal APIs are suitable for small endpoints or microservices; controllers for complex apps.");

            // SQL
            Add("SQL", Difficulty.Easy, "What is the difference between INNER and LEFT JOIN?",
                "INNER returns matching rows only; LEFT returns all left rows and matched right or NULLs.");
            Add("SQL", Difficulty.Medium, "Explain indexing strategy for read-heavy workloads.",
                "Create selective indexes, cover frequent queries; watch write overhead and size.");
            Add("SQL", Difficulty.Hard, "How do you handle deadlocks?",
                "Keep transactions short, consistent order of resources, retry on deadlock.");

            // JS
            Add("JavaScript", Difficulty.Easy, "What is event bubbling?",
                "Event propagation from target up to ancestors; can be stopped.");
            Add("JavaScript", Difficulty.Medium, "Explain closures.",
                "Function with lexical environment capturing variables from outer scope.");
            Add("JavaScript", Difficulty.Hard, "How does the event loop work?",
                "Call stack + task/microtask queues with prioritized execution.");

            // Add more variety
            for (int i = 0; i < 21; i++)
            {
                Add("C#", (Difficulty)(i % 3), $"C# question #{i + 1}",
                    "Sample reference answer for demonstration.");
            }

            await db.Questions.AddRangeAsync(items, ct);
            await db.SaveChangesAsync(ct);
        }
        if (!await db.AiProviders.AnyAsync(ct))
        {
            db.AiProviders.AddRange(
                new AiProvider { Id = Guid.NewGuid(), Name = "OpenAI (set key)", Kind = AiProviderKind.OpenAI, Model = "gpt-4o-mini", IsEnabled = false, ApiKeyEncrypted = _crypto.Encrypt("SET_ME"), CreatedUtc = DateTime.UtcNow },
                new AiProvider { Id = Guid.NewGuid(), Name = "Gemini (set key)", Kind = AiProviderKind.Gemini, Model = "gemini-1.5-pro", IsEnabled = false, ApiKeyEncrypted = _crypto.Encrypt("SET_ME"), CreatedUtc = DateTime.UtcNow }
            );
            await db.SaveChangesAsync(ct);
        }
    }
}
