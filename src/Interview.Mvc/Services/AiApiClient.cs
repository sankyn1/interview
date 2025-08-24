using Interview.Mvc.Models.Interview;
using System.Net.Http.Json;
using System.Text.Json;

namespace Interview.Mvc.Services;

public interface IAiApiClient
{
    Task<AiGenerateResultVm> GenerateAsync(AiGenerateVm vm, CancellationToken ct);
}

public class AiApiClient(HttpClient http) : IAiApiClient
{
    public async Task<AiGenerateResultVm> GenerateAsync(AiGenerateVm vm, CancellationToken ct)
    {
        var res = await http.PostAsJsonAsync("/api/ai/generate", vm, ct);
        res.EnsureSuccessStatusCode();
        var dto = await res.Content.ReadFromJsonAsync<AiGenerateResultVm>(cancellationToken: ct);
        return dto!;
    }

    public async Task<IReadOnlyList<(Guid Id, string Name, string Kind, string Model)>> GetEnabledProvidersAsync(CancellationToken ct)
    {
        var res = await http.GetAsync("/api/aiproviders/enabled", ct);
        res.EnsureSuccessStatusCode();
        using var stream = await res.Content.ReadAsStreamAsync(ct);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
        var list = new List<(Guid, string, string, string)>();
        foreach (var e in doc.RootElement.EnumerateArray())
        {
            var id = e.GetProperty("Id").GetGuid();
            var name = e.GetProperty("Name").GetString() ?? "";
            var kind = e.GetProperty("Kind").ToString();
            var model = e.GetProperty("Model").GetString() ?? "";
            list.Add((id, name, kind, model));
        }
        return list;
    }

}
