using Interview.Application.Ai.Dto;
using Interview.Domain.Entities;

namespace Interview.Infrastructure.Ai;

public class StubAiProviderClient 
{
    public Task<AiGenerateResponse> GenerateAsync(AiProvider provider, AiGenerateRequest req, CancellationToken ct)
    {
        var baseDiff = req.Difficulty.ToLower() switch
        {
            "easy" => "Easy",
            "medium" => "Medium",
            "hard" => "Hard",
            _ => "Medium"
        };
        var list = new List<AiQuestion>
        {
            new($"({req.Technology}) Explain {req.Technology} DI and why it matters.", baseDiff, "technical",
                "Dependency injection decouples components by providing dependencies externally."),
            new($"({req.Technology}) Code: Write a function to {req.ExperienceYears}+yrs level task.", baseDiff, "coding",
                "Provide a clean, efficient implementation with tests."),
            new("Describe a challenging bug you fixed and your approach.", baseDiff, "behavioral",
                "STAR method answer: Situation, Task, Action, Result.")
        };
        // crude token estimate
        var tokens = Math.Min(800, 50 + req.Context.Length / 4 + list.Sum(q => q.Text.Length) / 4);
        return Task.FromResult(new AiGenerateResponse(provider.Id, provider.Name, provider.Model, list, tokens));
    }
}
