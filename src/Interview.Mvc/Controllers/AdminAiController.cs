using Interview.Mvc.Models.Ai;
using Interview.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace Interview.Mvc.Controllers;

public class AdminAiController(IAiProvidersApiClient api) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
        => View(await api.GetAllAsync(HttpContext.RequestAborted));

    [HttpGet]
    public IActionResult Create() => View(new CreateAiProviderVm());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateAiProviderVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        await api.CreateAsync(vm, HttpContext.RequestAborted);
        TempData["Message"] = "AI provider created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var dto = await api.GetAsync(id, HttpContext.RequestAborted);
        if (dto is null) return RedirectToAction("Status", "Error", new { code = 404 });
        return View(new UpdateAiProviderVm
        {
            Name = dto.Name,
            Kind = dto.Kind,
            Model = dto.Model,
            IsEnabled = dto.IsEnabled,
            MaxRequestsPerDay = dto.MaxRequestsPerDay,
            MaxTokensPerDay = dto.MaxTokensPerDay
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UpdateAiProviderVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        await api.UpdateAsync(id, vm, HttpContext.RequestAborted);
        TempData["Message"] = "AI provider updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(Guid id, bool enabled)
    {
        await api.ToggleAsync(id, enabled, HttpContext.RequestAborted);
        TempData["Message"] = enabled ? "Provider enabled." : "Provider disabled.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RotateKey(Guid id, string newKey)
    {
        if (string.IsNullOrWhiteSpace(newKey))
        {
            TempData["Message"] = "Key cannot be empty.";
            return RedirectToAction(nameof(Index));
        }
        await api.RotateKeyAsync(id, newKey, HttpContext.RequestAborted);
        TempData["Message"] = "API key rotated.";
        return RedirectToAction(nameof(Index));
    }
}
