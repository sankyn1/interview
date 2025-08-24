using Interview.Application.Interviews.Abstractions;
using Interview.Application.Interviews.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Interview.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "HR,SuperAdmin")]
public class InterviewsController(IInterviewService svc) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<InterviewSummaryDto>> Create([FromBody] CreateInterviewRequest req, CancellationToken ct)
    {
        var vm = await svc.CreateAsync(req, ct);
        return CreatedAtAction(nameof(Get), new { id = vm.Id }, vm);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<object>> Get(Guid id, CancellationToken ct)
    {
        var iv = await svc.GetAsync(id, ct);
        return iv is null ? NotFound() : Ok(iv);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<InterviewSummaryDto>>> List(CancellationToken ct)
    {
        var list = await svc.ListAsync(ct);
        return Ok(list);
    }

    [HttpPost("{id:guid}/invite")]
    public async Task<ActionResult<InviteResponseDto>> Invite(Guid id, CancellationToken ct)
        => Ok(await svc.InviteAsync(id, ct));
}
