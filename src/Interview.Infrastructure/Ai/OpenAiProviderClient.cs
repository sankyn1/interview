using Interview.Application.Ai.Dto;
using Interview.Domain.Entities;
using Interview.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Interview.Infrastructure.Ai;

public class OpenAiProviderClient : IAiProviderClient
{
    private readonly ISecretCrypto _crypto;
    private readonly IHttpClientFactory _factory;
    private readonly IConfiguration _config;

    public OpenAiProviderClient(ISecretCrypto crypto, IHttpClientFactory factory, IConfiguration config)
    { _crypto = crypto; _factory = factory; _config = config; }

    public bool CanHandle(AiProviderKind kind) => kind == AiProviderKind.OpenAI;

    public async Task<AiGenerateResponse> GenerateAsync(AiProvider provider, AiGenerateRequest req, CancellationToken ct)
    {
        var http = _factory.CreateClient("openai");
        var key = _crypto.Decrypt(provider.ApiKeyEncrypted);
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);

        var prompt = PromptUtils.BuildUnifiedPrompt(req);
        var body = new
        {
            model = provider.Model,
            messages = new[] { new { role = "user", content = prompt } },
            temperature = 0.2,
            max_tokens = 800
        };

        var res = await http.PostAsJsonAsync("chat/completions", body, ct);
        res.EnsureSuccessStatusCode();
        var json = await res.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);

        var content = json.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "{}";
        var usageTokens = json.TryGetProperty("usage", out var usage)
            ? usage.TryGetProperty("total_tokens", out var tt) ? tt.GetInt32() : 300
            : 300;

        var (items, _) = PromptUtils.ParseJsonResult(content, usageTokens);
        if (items.Count == 0)
        {
            // fallback: put entire content as one question
            items = new List<AiQuestion> { new(content, req.Difficulty, "technical", "") };
        }

        return new AiGenerateResponse(provider.Id, provider.Name, provider.Model, items, usageTokens);
    }
}
