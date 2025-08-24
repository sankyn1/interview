using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;

namespace Interview.Mvc.Services;

public class AuthCookieHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _http;

    public AuthCookieHandler(IHttpContextAccessor http) => _http = http;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = _http.HttpContext?.Request.Cookies["auth_token"];
        if (!string.IsNullOrEmpty(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return base.SendAsync(request, cancellationToken);
    }
}
