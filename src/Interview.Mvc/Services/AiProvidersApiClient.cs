using System.Net.Http.Json;
using Interview.Mvc.Models.Ai;

namespace Interview.Mvc.Services;

public interface IAiProvidersApiClient
{
    Task<IReadOnlyList<AiProviderVm>> GetAllAsync(CancellationToken ct);
    Task<AiProviderVm?> GetAsync(Guid id, CancellationToken ct);
    Task<AiProviderVm> CreateAsync(CreateAiProviderVm vm, CancellationToken ct);
    Task UpdateAsync(Guid id, UpdateAiProviderVm vm, CancellationToken ct);
    Task RotateKeyAsync(Guid id, string newKey, CancellationToken ct);
    Task ToggleAsync(Guid id, bool enabled, CancellationToken ct);
}

public class AiProvidersApiClient(HttpClient http) : IAiProvidersApiClient
{
    public async Task<IReadOnlyList<AiProviderVm>> GetAllAsync(CancellationToken ct) =>
        await http.GetFromJsonAsync<IReadOnlyList<AiProviderVm>>("/api/aiproviders", ct) ?? [];

    public Task<AiProviderVm?> GetAsync(Guid id, CancellationToken ct) =>
        http.GetFromJsonAsync<AiProviderVm>($"/api/aiproviders/{id}", ct);

    public async Task<AiProviderVm> CreateAsync(CreateAiProviderVm vm, CancellationToken ct)
    {
        var res = await http.PostAsJsonAsync("/api/aiproviders", vm, ct);
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<AiProviderVm>(cancellationToken: ct))!;
    }

    public async Task UpdateAsync(Guid id, UpdateAiProviderVm vm, CancellationToken ct)
        => (await http.PutAsJsonAsync($"/api/aiproviders/{id}", vm, ct)).EnsureSuccessStatusCode();

    public async Task RotateKeyAsync(Guid id, string newKey, CancellationToken ct)
        => (await http.PostAsJsonAsync($"/api/aiproviders/{id}/rotate-key", newKey, ct)).EnsureSuccessStatusCode();

    public async Task ToggleAsync(Guid id, bool enabled, CancellationToken ct)
        => (await http.PostAsync($"/api/aiproviders/{id}/toggle?enabled={enabled}", null, ct)).EnsureSuccessStatusCode();
}
