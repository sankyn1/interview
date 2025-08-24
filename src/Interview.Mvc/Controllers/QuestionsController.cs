using Interview.Mvc.Models.Questions;
using Interview.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace Interview.Mvc.Controllers;

[Route("[controller]/[action]")]
public class QuestionsController(IQuestionsApiClient api, ILogger<QuestionsController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PagedRequest request)
    {
        try
        {
            var result = await api.SearchAsync(request, HttpContext.RequestAborted);
            ViewBag.Request = request;
            return View(result);
        }
        catch (UnauthorizedAccessException)
        {
            return RedirectToAction("Status", "Error", new { code = 401 });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        try
        {
            var dto = await api.GetAsync(id, HttpContext.RequestAborted);
            if (dto is null) return RedirectToAction("Status", "Error", new { code = 404 });
            var vm = new UpdateQuestionRequest { Technology = dto.Technology, Difficulty = dto.Difficulty, Text = dto.Text, Answer = dto.Answer, IsActive = dto.IsActive };
            ViewBag.Id = id;
            return View(vm);
        }
        catch (UnauthorizedAccessException)
        {
            return RedirectToAction("Status", "Error", new { code = 401 });
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateQuestionRequest vm)
    {
        if (!ModelState.IsValid) return View(vm);
        try
        {
            await api.CreateAsync(vm, HttpContext.RequestAborted);
            TempData["Message"] = "Question created.";
            return RedirectToAction(nameof(Index));
        }
        catch (UnauthorizedAccessException)
        {
            return RedirectToAction("Status", "Error", new { code = 401 });
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UpdateQuestionRequest vm)
    {
        if (!ModelState.IsValid) { ViewBag.Id = id; return View(vm); }
        try
        {
            await api.UpdateAsync(id, vm, HttpContext.RequestAborted);
            TempData["Message"] = "Question updated.";
            return RedirectToAction(nameof(Index));
        }
        catch (UnauthorizedAccessException)
        {
            return RedirectToAction("Status", "Error", new { code = 401 });
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await api.DeleteAsync(id, HttpContext.RequestAborted);
            TempData["Message"] = "Question deleted.";
            return RedirectToAction(nameof(Index));
        }
        catch (UnauthorizedAccessException)
        {
            return RedirectToAction("Status", "Error", new { code = 401 });
        }
    }
}
