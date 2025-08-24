using System.Net;

namespace Interview.Mvc.Services;

public class ApiErrorHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var res = await base.SendAsync(request, ct);
        if (res.StatusCode == HttpStatusCode.Unauthorized)
        {
            // Optional: read body for diagnostics (not shown to user)
            var body = await res.Content.ReadAsStringAsync(ct);
            throw new UnauthorizedAccessException(string.IsNullOrWhiteSpace(body) ? "Unauthorized" : body);
        }
        return res;
    }
}
