using Interview.Application.Common;
using Interview.Application.Questions.Abstractions;
using Interview.Application.Questions.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Interview.WebApi.Controllers;

[Authorize(Policy = "CanManageQuestions")]
[ApiController]
[Route("api/[controller]")]
public class QuestionsController : ControllerBase
{
    private readonly IQuestionService _service;

    public QuestionsController(IQuestionService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<QuestionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchAsync([FromQuery] PagedRequest request, CancellationToken ct)
        => Ok(await _service.SearchAsync(request, ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(QuestionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAsync(Guid id, CancellationToken ct)
    {
        var item = await _service.GetAsync(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [ProducesResponseType(typeof(QuestionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAsync([FromBody] CreateQuestionRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);

        // Avoid potential route generation issues with CreatedAtAction by using explicit URI.
        var location = $"/api/questions/{created.Id}";
        return Created(location, created);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] UpdateQuestionRequest request, CancellationToken ct)
    {
        var ok = await _service.UpdateAsync(id, request, ct);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken ct)
    {
        var ok = await _service.DeleteAsync(id, ct);
        return ok ? NoContent() : NotFound();
    }
}
