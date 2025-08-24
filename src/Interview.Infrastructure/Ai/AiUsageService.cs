using Interview.Domain.Entities;
using Interview.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Interview.Infrastructure.Ai;

public class AiUsageService : IAiUsageService
{
    private readonly InterviewDbContext _db;
    public AiUsageService(InterviewDbContext db) { _db = db; }

    public async Task EnsureWithinLimitsAsync(Guid userId, AiProvider provider, CancellationToken ct)
    {
        var day = DateOnly.FromDateTime(DateTime.UtcNow);
        var usage = await _db.AiUsages.FirstOrDefaultAsync(
            x => x.UserId == userId && x.ProviderId == provider.Id && x.Day == day, ct);

        if (provider.MaxRequestsPerDay.HasValue && usage?.Requests >= provider.MaxRequestsPerDay.Value)
            throw new InvalidOperationException("Daily request limit reached.");
        if (provider.MaxTokensPerDay.HasValue && (usage?.TokensUsed ?? 0) >= provider.MaxTokensPerDay.Value)
            throw new InvalidOperationException("Daily token limit reached.");
    }

    public async Task IncrementAsync(Guid userId, AiProvider provider, int tokens, CancellationToken ct)
    {
        var day = DateOnly.FromDateTime(DateTime.UtcNow);
        var usage = await _db.AiUsages.FirstOrDefaultAsync(
            x => x.UserId == userId && x.ProviderId == provider.Id && x.Day == day, ct);
        if (usage is null)
        {
            usage = new AiUsage
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ProviderId = provider.Id,
                Day = day,
                Requests = 0,
                TokensUsed = 0,
                UpdatedUtc = DateTime.UtcNow
            };
            _db.AiUsages.Add(usage);
        }
        usage.Requests += 1;
        usage.TokensUsed += Math.Max(0, tokens);
        usage.UpdatedUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }
}
