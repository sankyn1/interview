using Interview.Domain.Common;

namespace Interview.WebApi.Middleware;

public class CorrelationMiddleware(RequestDelegate next, ILogger<CorrelationMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        var cid = context.Request.Headers.TryGetValue(HttpHeaders.CorrelationId, out var values)
            ? values.ToString()
            : Guid.NewGuid().ToString();

        context.Response.Headers[HttpHeaders.CorrelationId] = cid;

        using (logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = cid }))
        {
            await next(context);
        }
    }
}

public static class CorrelationExtensions
{
    public static IApplicationBuilder UseCorrelationId(this IApplicationBuilder app) =>
        app.UseMiddleware<CorrelationMiddleware>();
}
