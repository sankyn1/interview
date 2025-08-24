using Interview.Application.Ai.Dto;

namespace Interview.Application.Ai;

public interface IAiProviderService
{
    Task<IReadOnlyList<AiProviderDto>> GetAllAsync(CancellationToken ct);
    Task<AiProviderDto?> GetAsync(Guid id, CancellationToken ct);
    Task<AiProviderDto> CreateAsync(CreateAiProviderRequest req, CancellationToken ct);
    Task<bool> UpdateAsync(Guid id, UpdateAiProviderRequest req, CancellationToken ct);
    Task<bool> RotateKeyAsync(Guid id, string newApiKeyPlain, CancellationToken ct);
    Task<bool> ToggleAsync(Guid id, bool enabled, CancellationToken ct);
}
