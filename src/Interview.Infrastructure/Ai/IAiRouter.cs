using System.Security.Claims;
using Interview.Application.Ai.Dto;

public interface IAiRouter
{
    Task<AiGenerateResponse> GenerateAsync(Guid userId, AiGenerateRequest req, ClaimsPrincipal user, CancellationToken ct);
}
