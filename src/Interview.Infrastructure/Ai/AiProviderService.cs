using Interview.Application.Ai;
using Interview.Application.Ai.Dto;
using Interview.Domain.Entities;
using Interview.Infrastructure.Persistence;
using Interview.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace Interview.Infrastructure.Ai;

public class AiProviderService : IAiProviderService
{
    private readonly InterviewDbContext _db;
    private readonly ISecretCrypto _crypto;

    public AiProviderService(InterviewDbContext db, ISecretCrypto crypto)
    {
        _db = db; _crypto = crypto;
    }

    public async Task<IReadOnlyList<AiProviderDto>> GetAllAsync(CancellationToken ct)
        => await _db.AiProviders.AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new AiProviderDto(x.Id, x.Name, x.Kind, x.Model, x.IsEnabled, x.MaxRequestsPerDay, x.MaxTokensPerDay, x.CreatedUtc, x.UpdatedUtc))
            .ToListAsync(ct);

    public async Task<AiProviderDto?> GetAsync(Guid id, CancellationToken ct)
        => await _db.AiProviders.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new AiProviderDto(x.Id, x.Name, x.Kind, x.Model, x.IsEnabled, x.MaxRequestsPerDay, x.MaxTokensPerDay, x.CreatedUtc, x.UpdatedUtc))
            .FirstOrDefaultAsync(ct);

    public async Task<AiProviderDto> CreateAsync(CreateAiProviderRequest req, CancellationToken ct)
    {
        var entity = new AiProvider
        {
            Id = Guid.NewGuid(),
            Name = req.Name,
            Kind = req.Kind,
            Model = req.Model,
            IsEnabled = req.IsEnabled,
            ApiKeyEncrypted = _crypto.Encrypt(req.ApiKeyPlain),
            MaxRequestsPerDay = req.MaxRequestsPerDay,
            MaxTokensPerDay = req.MaxTokensPerDay,
            CreatedUtc = DateTime.UtcNow
        };
        _db.AiProviders.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new AiProviderDto(entity.Id, entity.Name, entity.Kind, entity.Model, entity.IsEnabled, entity.MaxRequestsPerDay, entity.MaxTokensPerDay, entity.CreatedUtc, entity.UpdatedUtc);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateAiProviderRequest req, CancellationToken ct)
    {
        var e = await _db.AiProviders.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return false;
        e.Name = req.Name;
        e.Kind = req.Kind;
        e.Model = req.Model;
        e.IsEnabled = req.IsEnabled;
        e.MaxRequestsPerDay = req.MaxRequestsPerDay;
        e.MaxTokensPerDay = req.MaxTokensPerDay;
        e.UpdatedUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> RotateKeyAsync(Guid id, string newApiKeyPlain, CancellationToken ct)
    {
        var e = await _db.AiProviders.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return false;
        e.ApiKeyEncrypted = _crypto.Encrypt(newApiKeyPlain);
        e.UpdatedUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> ToggleAsync(Guid id, bool enabled, CancellationToken ct)
    {
        var e = await _db.AiProviders.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return false;
        e.IsEnabled = enabled;
        e.UpdatedUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
