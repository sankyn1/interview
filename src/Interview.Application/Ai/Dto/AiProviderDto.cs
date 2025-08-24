using Interview.Domain.Entities;

namespace Interview.Application.Ai.Dto;

public record AiProviderDto(
    Guid Id, string Name, AiProviderKind Kind, string Model, bool IsEnabled,
    int? MaxRequestsPerDay, int? MaxTokensPerDay, DateTime CreatedUtc, DateTime? UpdatedUtc);

public record CreateAiProviderRequest(
    string Name, AiProviderKind Kind, string Model, string ApiKeyPlain,
    bool IsEnabled, int? MaxRequestsPerDay, int? MaxTokensPerDay);

public record UpdateAiProviderRequest(
    string Name, AiProviderKind Kind, string Model,
    bool IsEnabled, int? MaxRequestsPerDay, int? MaxTokensPerDay);
