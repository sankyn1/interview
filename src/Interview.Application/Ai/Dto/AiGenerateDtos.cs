using Interview.Domain.Entities;

namespace Interview.Application.Ai.Dto;

public record AiGenerateRequest(
    string Technology,            // e.g. ".NET"
    int ExperienceYears,          // e.g. 3
    string Difficulty,            // "easy"|"medium"|"hard"
    string Context,               // optional resume/notes
    string Language = "en",    // optional i18n
Guid? ProviderId = null); // NEW

public record AiQuestion(string Text, string Difficulty, string Type, string ReferenceAnswer);

public record AiGenerateResponse(
    Guid ProviderId, string ProviderName, string Model,
    IList<AiQuestion> Questions, int EstimatedTokens);
