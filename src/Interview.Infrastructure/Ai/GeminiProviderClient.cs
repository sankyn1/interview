using System.Net.Http.Json;
using System.Text.Json;
using Interview.Application.Ai.Dto;
using Interview.Domain.Entities;
using Interview.Infrastructure.Security;

namespace Interview.Infrastructure.Ai;

public class GeminiProviderClient : IAiProviderClient
{
    private readonly ISecretCrypto _crypto;
    private readonly IHttpClientFactory _factory;

    public GeminiProviderClient(ISecretCrypto crypto, IHttpClientFactory factory)
    { _crypto = crypto; _factory = factory; }

    public bool CanHandle(AiProviderKind kind) => kind == AiProviderKind.Gemini;

    public async Task<AiGenerateResponse> GenerateAsync(AiProvider provider, AiGenerateRequest req, CancellationToken ct)
    {
        var key = _crypto.Decrypt(provider.ApiKeyEncrypted);
        var http = _factory.CreateClient("gemini");

        var prompt = PromptUtils.BuildUnifiedPrompt(req);

        // Force JSON output and give more room for the model to finish
        var url = $"models/{provider.Model}:generateContent?key={Uri.EscapeDataString(key)}";
        var body = new
        {
            contents = new[]
            {
                new {
                    role = "user",
                    parts = new object[] { new { text = prompt } }
                }
            },
            generationConfig = new
            {
                temperature = 0.2,
                maxOutputTokens = 1024,                // increase a bit to avoid MAX_TOKENS
                responseMimeType = "application/json"  // ask for strict JSON
            }
            // You can add safetySettings here if needed
        };

        var res = await http.PostAsJsonAsync(url, body, ct);
        res.EnsureSuccessStatusCode();
        var root = await res.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);

        // Usage tokens
        var usageTokens = 300;
        if (root.TryGetProperty("usageMetadata", out var um))
        {
            if (um.TryGetProperty("totalTokenCount", out var total)) usageTokens = total.GetInt32();
        }

        // Handle finish reason info (best effort)
        string? finish = null;
        try
        {
            finish = root.GetProperty("candidates")[0].GetProperty("finishReason").GetString();
        }
        catch { /* ignore */ }

        // Extract the textual content safely
        // Prefer parts[...].text if present; otherwise, try whole content json string.
        string contentText = "{}";
        try
        {
            var cand0 = root.GetProperty("candidates")[0];
            if (cand0.TryGetProperty("content", out var content) &&
                content.TryGetProperty("parts", out var parts) &&
                parts.ValueKind == JsonValueKind.Array)
            {
                // Concatenate any text parts (some responses chunk JSON into multiple parts)
                var texts = new List<string>();
                foreach (var p in parts.EnumerateArray())
                {
                    if (p.TryGetProperty("text", out var txt))
                        texts.Add(txt.GetString() ?? "");
                }
                var joined = string.Join("", texts).Trim();
                if (!string.IsNullOrWhiteSpace(joined))
                    contentText = joined;
            }
        }
        catch { /* ignore */ }

        // If no text found in parts (like your sample), fallback:
        if (string.IsNullOrWhiteSpace(contentText))
        {
            // Some models may return structured fields only; we can construct a minimal JSON
            contentText = @"{""questions"":[]}";
        }

        // Parse JSON; if empty, fallback to a single “raw” question
        var (items, _) = PromptUtils.ParseJsonResult(contentText, usageTokens);
        if (items.Count == 0)
        {
            // Graceful fallback if finishReason was MAX_TOKENS or parsing failed
            var msg = finish == "MAX_TOKENS"
                ? "The model truncated output (MAX_TOKENS). Try again or reduce context."
                : "Model did not return JSON; showing raw response header.";
            items = new List<AiQuestion>
            {
                new AiQuestion(msg, req.Difficulty, "technical", "")
            };
        }

        return new AiGenerateResponse(provider.Id, provider.Name, provider.Model, items, usageTokens);
    }
}
