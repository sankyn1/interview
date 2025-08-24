using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Interview.WebApi.Middleware;

public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    public async Task Invoke(HttpContext ctx)
    {
        try
        {
            await next(ctx);
        }
        catch (ValidationException vex)
        {
            ctx.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            ctx.Response.ContentType = "application/problem+json";

            var pd = new ValidationProblemDetails(
                vex.Errors
                   .GroupBy(e => e.PropertyName)
                   .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
            {
                Title = "Validation failed",
                Status = StatusCodes.Status400BadRequest,
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Instance = ctx.Request.Path
            };

            logger.LogWarning("Validation failed: {@Errors}", pd.Errors);
            await ctx.Response.WriteAsync(JsonSerializer.Serialize(pd));
        }
        catch (Exception ex)
        {
            var status = (int)HttpStatusCode.InternalServerError;
            ctx.Response.StatusCode = status;
            ctx.Response.ContentType = "application/problem+json";

            var pd = new ProblemDetails
            {
                Title = "An unexpected error occurred",
                Status = status,
                Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                Instance = ctx.Request.Path,
                Detail = "Please contact support with the correlation id."
            };

            logger.LogError(ex, "Unhandled exception at {Path}", ctx.Request.Path);
            await ctx.Response.WriteAsync(JsonSerializer.Serialize(pd));
        }
    }
}

public static class ErrorHandlingExtensions
{
    public static IApplicationBuilder UseApiErrorHandling(this IApplicationBuilder app) =>
        app.UseMiddleware<ErrorHandlingMiddleware>();
}
