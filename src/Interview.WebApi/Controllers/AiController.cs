using System.Security.Claims;
using Interview.Application.Ai.Dto;
using Interview.Infrastructure.Ai;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Interview.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin,HR,Interviewer")]
public class AiController(IAiRouter router) : ControllerBase
{
    [HttpPost("generate")]
    public async Task<ActionResult<AiGenerateResponse>> Generate([FromBody] AiGenerateRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Technology)) req = req with { Technology = ".NET" };
        if (string.IsNullOrWhiteSpace(req.Difficulty)) req = req with { Difficulty = "medium" };
        if (req.ExperienceYears <= 0) req = req with { ExperienceYears = 1 };

        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrWhiteSpace(sub)) return Unauthorized();

        var userId = Guid.TryParse(sub, out var g) ? g : Guid.NewGuid();
        var result = await router.GenerateAsync(userId, req, User, ct); // pass User
        return Ok(result);
    }
}
