namespace Interview.Domain.Entities;

public enum AiProviderKind { OpenAI = 1, Gemini = 2, Claude = 3, Ollama = 4 }

public class AiProvider
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";              // display name
    public AiProviderKind Kind { get; set; }
    public string Model { get; set; } = "";             // e.g., gpt-4o-mini
    public bool IsEnabled { get; set; }

    // Encrypted API key (base64 of nonce + ciphertext + tag)
    public string ApiKeyEncrypted { get; set; } = "";

    // Basic limits (per day)
    public int? MaxRequestsPerDay { get; set; }
    public int? MaxTokensPerDay { get; set; }

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedUtc { get; set; }
}
