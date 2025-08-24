using System.Diagnostics;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;

namespace Interview.Mvc.Services;

public class CorrelationHandler(IHttpContextAccessor http) : DelegatingHandler
{
    private const string CorrelationIdHeader = "X-Correlation-ID"; // Define the header name explicitly  

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var ctx = http.HttpContext;
        var existing = ctx?.TraceIdentifier;
        var corr = string.IsNullOrWhiteSpace(existing) ? Activity.Current?.Id ?? Guid.NewGuid().ToString() : existing!;
        request.Headers.TryAddWithoutValidation(CorrelationIdHeader, corr); // Use the explicit header name  

        // also mirror to request header for server logs (Kestrel)  
        if (!ctx!.Request.Headers.ContainsKey(CorrelationIdHeader))
            ctx.Request.Headers[CorrelationIdHeader] = corr;

        return base.SendAsync(request, cancellationToken);
    }
}
    