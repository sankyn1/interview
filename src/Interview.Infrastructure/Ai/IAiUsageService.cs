using Interview.Domain.Entities;

namespace Interview.Infrastructure.Ai;

public interface IAiUsageService
{
    Task EnsureWithinLimitsAsync(Guid userId, AiProvider provider, CancellationToken ct);
    Task IncrementAsync(Guid userId, AiProvider provider, int tokens, CancellationToken ct);
}
