using Interview.Application.Ai.Dto;
using Interview.Domain.Entities;

namespace Interview.Infrastructure.Ai;

public interface IAiProviderClient
{
    bool CanHandle(AiProviderKind kind);
    Task<AiGenerateResponse> GenerateAsync(AiProvider provider, AiGenerateRequest req, CancellationToken ct);
}
