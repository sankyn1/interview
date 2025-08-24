using System.ComponentModel.DataAnnotations;

namespace Interview.Mvc.Models.Ai;

public enum AiProviderKind { OpenAI = 1, Gemini = 2, Claude = 3, Ollama = 4 }

public record AiProviderVm(Guid Id, string Name, AiProviderKind Kind, string Model, bool IsEnabled, int? MaxRequestsPerDay, int? MaxTokensPerDay);

public class CreateAiProviderVm
{
    [Required, StringLength(80)] public string Name { get; set; } = "";
    [Required] public AiProviderKind Kind { get; set; } = AiProviderKind.OpenAI;
    [Required, StringLength(120)] public string Model { get; set; } = "";
    [Required, StringLength(400)] public string ApiKeyPlain { get; set; } = "";
    public bool IsEnabled { get; set; } = false;
    [Range(1, int.MaxValue)] public int? MaxRequestsPerDay { get; set; }
    [Range(1, int.MaxValue)] public int? MaxTokensPerDay { get; set; }
}

public class UpdateAiProviderVm
{
    [Required, StringLength(80)] public string Name { get; set; } = "";
    [Required] public AiProviderKind Kind { get; set; } = AiProviderKind.OpenAI;
    [Required, StringLength(120)] public string Model { get; set; } = "";
    public bool IsEnabled { get; set; } = false;
    [Range(1, int.MaxValue)] public int? MaxRequestsPerDay { get; set; }
    [Range(1, int.MaxValue)] public int? MaxTokensPerDay { get; set; }
}
