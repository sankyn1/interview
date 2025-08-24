using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Interview.Application.Ai.Dto;
using Interview.Domain.Entities;
using Interview.Infrastructure.Security;

namespace Interview.Infrastructure.Ai;

public class ClaudeProviderClient : IAiProviderClient
{
    private readonly ISecretCrypto _crypto;
    private readonly IHttpClientFactory _factory;

    public ClaudeProviderClient(ISecretCrypto crypto, IHttpClientFactory factory)
    { _crypto = crypto; _factory = factory; }

    public bool CanHandle(AiProviderKind kind) => kind == AiProviderKind.Claude;

    public async Task<AiGenerateResponse> GenerateAsync(AiProvider provider, AiGenerateRequest req, CancellationToken ct)
    {
        var http = _factory.CreateClient("claude");
        var key = _crypto.Decrypt(provider.ApiKeyEncrypted);

        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
        http.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");

        var prompt = PromptUtils.BuildUnifiedPrompt(req);
        var body = new
        {
            model = provider.Model,                   // e.g., "claude-3-5-sonnet-20240620"
            max_tokens = 800,
            temperature = 0.2,
            messages = new[] { new { role = "user", content = prompt } }
        };

        var res = await http.PostAsJsonAsync("messages", body, ct);
        res.EnsureSuccessStatusCode();
        var json = await res.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);

        var content = json.GetProperty("content")[0].GetProperty("text").GetString() ?? "{}";

        var usageTokens = json.TryGetProperty("usage", out var usage)
            ? (usage.TryGetProperty("input_tokens", out var i) ? i.GetInt32() : 0) +
              (usage.TryGetProperty("output_tokens", out var o) ? o.GetInt32() : 300)
            : 300;

        var (items, _) = PromptUtils.ParseJsonResult(content, usageTokens);
        if (items.Count == 0) items = new List<AiQuestion> { new(content, req.Difficulty, "technical", "") };

        return new AiGenerateResponse(provider.Id, provider.Name, provider.Model, items, usageTokens);
    }
}
