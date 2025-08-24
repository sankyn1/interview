using Interview.Application.Ai;
using Interview.Application.Ai.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Interview.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin")]
public class AiProvidersController(IAiProviderService svc) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AiProviderDto>>> GetAll(CancellationToken ct)
        => Ok(await svc.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AiProviderDto>> Get(Guid id, CancellationToken ct)
    {
        var item = await svc.GetAsync(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<AiProviderDto>> Create([FromBody] CreateAiProviderRequest req, CancellationToken ct)
    {
        var created = await svc.CreateAsync(req, ct);
        return Created($"/api/aiproviders/{created.Id}", created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAiProviderRequest req, CancellationToken ct)
        => await svc.UpdateAsync(id, req, ct) ? NoContent() : NotFound();

    [HttpPost("{id:guid}/rotate-key")]
    public async Task<IActionResult> RotateKey(Guid id, [FromBody] string newApiKey, CancellationToken ct)
        => await svc.RotateKeyAsync(id, newApiKey, ct) ? NoContent() : NotFound();

    [HttpPost("{id:guid}/toggle")]
    public async Task<IActionResult> Toggle(Guid id, [FromQuery] bool enabled, CancellationToken ct)
        => await svc.ToggleAsync(id, enabled, ct) ? NoContent() : NotFound();


    [HttpGet("enabled")]
    [Authorize(Roles = "SuperAdmin,HR,Interviewer")]
    public async Task<ActionResult<IReadOnlyList<object>>> GetEnabled(CancellationToken ct)
    {
        var list = await svc.GetAllAsync(ct);
        return Ok(list.Where(x => x.IsEnabled)
                      .Select(x => new { x.Id, x.Name, x.Kind, x.Model })
                      .ToList());
    }
}
