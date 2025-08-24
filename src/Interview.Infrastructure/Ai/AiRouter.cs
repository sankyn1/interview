using Interview.Application.Ai.Dto;
using Interview.Domain.Entities;
using Interview.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Interview.Infrastructure.Ai;

public class AiRouter : IAiRouter
{
    private readonly InterviewDbContext _db;
    private readonly IAiUsageService _usage;
    private readonly IEnumerable<IAiProviderClient> _clients;

    public AiRouter(InterviewDbContext db, IAiUsageService usage, IEnumerable<IAiProviderClient> clients)
    {
        _db = db; _usage = usage; _clients = clients;
    }

    public async Task<AiGenerateResponse> GenerateAsync(Guid userId, AiGenerateRequest req, ClaimsPrincipal user, CancellationToken ct)
    {
        var provider = await PickProviderAsync(req.ProviderId, user, ct);
        if (provider is null) throw new InvalidOperationException("No enabled AI provider.");

        await _usage.EnsureWithinLimitsAsync(userId, provider, ct);

        var client = _clients.FirstOrDefault(c => c.CanHandle(provider.Kind))
                    ?? throw new InvalidOperationException($"No client for {provider.Kind}");

        var resp = await client.GenerateAsync(provider, req, ct);
        await _usage.IncrementAsync(userId, provider, resp.EstimatedTokens, ct);
        return resp;
    }


    private async Task<AiProvider?> PickProviderAsync(Guid? specificId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (specificId.HasValue)
            return await _db.AiProviders.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == specificId.Value && p.IsEnabled, ct);

        // role-based defaults: adjust as you wish
        var roleOrder = new List<(string Role, AiProviderKind Kind)>
    {
        ("Interviewer", AiProviderKind.Claude),
        ("HR",          AiProviderKind.OpenAI),
        ("SuperAdmin",  AiProviderKind.OpenAI)
    };

        foreach (var (role, kind) in roleOrder)
        {
            if (user.IsInRole(role))
            {
                var p = await _db.AiProviders.AsNoTracking()
                    .Where(x => x.IsEnabled && x.Kind == kind)
                    .OrderBy(x => x.CreatedUtc)
                    .FirstOrDefaultAsync(ct);
                if (p is not null) return p;
            }
        }

        // fallback: first enabled provider
        return await _db.AiProviders.AsNoTracking()
            .Where(p => p.IsEnabled)
            .OrderBy(p => p.CreatedUtc)
            .FirstOrDefaultAsync(ct);
    }

}
