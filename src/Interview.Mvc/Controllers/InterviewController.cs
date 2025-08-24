using Interview.Mvc.Models.Interview;
using Interview.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace Interview.Mvc.Controllers;

public class InterviewController(IAiApiClient ai) : Controller
{
    [HttpGet]
    public IActionResult Live() => View(new AiGenerateVm());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Generate(AiGenerateVm vm)
    {
        try
        {
            var result = await ai.GenerateAsync(vm, HttpContext.RequestAborted);
            return PartialView("_AiResult", result);
        }
        catch (UnauthorizedAccessException)
        {
            return RedirectToAction("Status", "Error", new { code = 401 });
        }

        catch (Exception)
        {
            return RedirectToAction("Status", "Error", new { code = 500 });
        }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> FollowUp(Guid? providerId, string technology, int experienceYears, string difficulty, string context)
    {
        var vm = new AiGenerateVm
        {
            ProviderId = providerId,
            Technology = string.IsNullOrWhiteSpace(technology) ? ".NET" : technology,
            ExperienceYears = experienceYears <= 0 ? 1 : experienceYears,
            Difficulty = string.IsNullOrWhiteSpace(difficulty) ? "medium" : difficulty,
            Context = context ?? string.Empty,
            Language = "en"
        };

        try
        {
            var result = await ai.GenerateAsync(vm, HttpContext.RequestAborted);
            return PartialView("_AiResult", result);
        }
        catch (UnauthorizedAccessException)
        {
            return RedirectToAction("Status", "Error", new { code = 401 });
        }
        catch
        {
            return RedirectToAction("Status", "Error", new { code = 500 });
        }
    }


}
