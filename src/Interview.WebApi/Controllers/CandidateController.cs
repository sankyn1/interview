using Interview.Infrastructure.Persistence;
using Interview.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Interview.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CandidateController(IGuestTokenService tokens, InterviewDbContext db) : ControllerBase
{
    [HttpGet("validate")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> Validate([FromQuery] string token, CancellationToken ct)
    {
        if (!tokens.TryValidate(token, out var iid, out var email)) return Unauthorized();
        var iv = await db.Interviews.AsNoTracking().FirstOrDefaultAsync(x => x.Id == iid, ct);
        if (iv is null) return NotFound();
        return Ok(new { title = iv.Title, candidate = iv.CandidateName, email });
    }
}
