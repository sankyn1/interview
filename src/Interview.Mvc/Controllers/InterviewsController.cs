using Interview.Application.Interviews.Dto;
using Interview.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Interview.Mvc.Controllers;


[Route("[controller]/[action]")]
public class InterviewsController(IInterviewsApiClient api) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        IReadOnlyList<InterviewSummaryDto> list =
            await api.ListAsync(HttpContext.RequestAborted);
        return View(list);
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateInterviewRequest(
        Title: "", CandidateName: "", CandidateEmail: "",
        TechnologiesCsv: ".NET,SQL", ExperienceYears: 3,
        StartsUtc: DateTime.UtcNow.AddDays(1), DurationMinutes: 60,
        InterviewerUserId: null));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateInterviewRequest vm)
    {
        await api.CreateAsync(vm, HttpContext.RequestAborted);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Invite(Guid id)
    {
        var link = await api.InviteAsync(id, HttpContext.RequestAborted);
        if (link is not null) TempData["InviteLink"] = link;
        return RedirectToAction(nameof(Index));
    }
}
