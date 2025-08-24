using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Interview.Infrastructure.Persistence;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<InterviewDbContext>
{
    public InterviewDbContext CreateDbContext(string[] args)
    {
        // Prefer env var if set: ConnectionStrings__Default
        // (Handy for CI or when appsettings are not in this project)
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            // Try local appsettings in current folder (optional)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            // Try WebApi appsettings (common when running dotnet-ef from solution root)
            .AddJsonFile(Path.Combine(GetWebApiDir(), "appsettings.json"), optional: true)
            .AddJsonFile(Path.Combine(GetWebApiDir(), "appsettings.Development.json"), optional: true)
            .AddEnvironmentVariables();

      

        var config = builder.Build();

        var conn = config.GetConnectionString("Default")
                   ?? Environment.GetEnvironmentVariable("ConnectionStrings__Default")
                   ?? "Host=localhost;Port=5432;Database=interview_db;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<InterviewDbContext>()
            .UseNpgsql(conn)
            .Options;

        return new InterviewDbContext(options);
    }

    private static string GetWebApiDir()
    {
        // Resolve to src/Interview.WebApi relative to solution root when running design-time tools.
        // If not found, return current directory to keep AddJsonFile optional.
        var current = Directory.GetCurrentDirectory();
        // Look upward for 'src' then Interview.WebApi
        var probe = current;
        for (int i = 0; i < 6; i++)
        {
            var candidate = Path.Combine(probe, "src", "Interview.WebApi");
            if (Directory.Exists(candidate)) return candidate;
            probe = Directory.GetParent(probe)?.FullName ?? probe;
        }
        return current;
    }
}
