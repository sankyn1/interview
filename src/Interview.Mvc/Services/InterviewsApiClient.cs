using System.Net.Http.Json;
using Interview.Application.Interviews.Dto;

namespace Interview.Mvc.Services;

public interface IInterviewsApiClient
{
    Task<IReadOnlyList<InterviewSummaryDto>> ListAsync(CancellationToken ct);
    Task CreateAsync(CreateInterviewRequest req, CancellationToken ct);
    Task<string?> InviteAsync(Guid id, CancellationToken ct);
}

public class InterviewsApiClient(HttpClient http) : IInterviewsApiClient
{
    public async Task<IReadOnlyList<InterviewSummaryDto>> ListAsync(CancellationToken ct) =>
        await http.GetFromJsonAsync<IReadOnlyList<InterviewSummaryDto>>("/api/interviews", ct) ?? [];

    public async Task CreateAsync(CreateInterviewRequest req, CancellationToken ct)
    {
        var r = await http.PostAsJsonAsync("/api/interviews", req, ct);
        r.EnsureSuccessStatusCode();
    }

    public async Task<string?> InviteAsync(Guid id, CancellationToken ct)
    {
        var r = await http.PostAsync($"/api/interviews/{id}/invite", null, ct);
        r.EnsureSuccessStatusCode();
        var data = await r.Content.ReadFromJsonAsync<InviteResponseDto>(cancellationToken: ct);
        return data?.GuestUrl;
    }
}
