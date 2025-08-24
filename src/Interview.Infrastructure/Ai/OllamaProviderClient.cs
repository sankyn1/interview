using Interview.Application.Ai.Dto;
using Interview.Domain.Entities;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

namespace Interview.Infrastructure.Ai;

public class OllamaProviderClient : IAiProviderClient
{
    private readonly IHttpClientFactory _factory;
    private readonly IConfiguration _config;

    public OllamaProviderClient(IHttpClientFactory factory, IConfiguration config)
    { _factory = factory; _config = config; }

    public bool CanHandle(AiProviderKind kind) => kind == AiProviderKind.Ollama;

    public async Task<AiGenerateResponse> GenerateAsync(AiProvider provider, AiGenerateRequest req, CancellationToken ct)
    {
        var http = _factory.CreateClient("ollama");
        var prompt = PromptUtils.BuildUnifiedPrompt(req);
        var body = new { model = provider.Model, prompt, stream = false };

        var res = await http.PostAsJsonAsync("generate", body, ct);
        res.EnsureSuccessStatusCode();
        var json = await res.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);

        // ollama returns { response: "...", eval_count?: n }
        var content = json.TryGetProperty("response", out var r) ? r.GetString() ?? "{}" : "{}";
        var usageTokens = json.TryGetProperty("eval_count", out var e) ? e.GetInt32() : 300;

        var (items, _) = PromptUtils.ParseJsonResult(content, usageTokens);
        if (items.Count == 0) items = new List<AiQuestion> { new(content, req.Difficulty, "technical", "") };

        return new AiGenerateResponse(provider.Id, provider.Name, provider.Model, items, usageTokens);
    }
}
