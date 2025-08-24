using Microsoft.AspNetCore.Mvc;

namespace Interview.Mvc.Controllers;

[Route("[controller]/[action]")]
public class CandidateController(IConfiguration cfg, IHttpClientFactory httpFactory) : Controller
{
    private HttpClient CreateApi()
    {
        var client = httpFactory.CreateClient(nameof(AuthController));
        client.BaseAddress = new Uri(cfg["Api:BaseUrl"]!);
        return client;
    }

    [HttpGet]
    public async Task<IActionResult> Join(string token)
    {
        var _api = CreateApi();
        if (string.IsNullOrWhiteSpace(token))
            return RedirectToAction("Status", "Error", new { code = 400 });

        var url = $"/api/candidate/validate?token={Uri.EscapeDataString(token)}";
        var resp = await _api.GetAsync(url, HttpContext.RequestAborted);

        if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            return RedirectToAction("Status", "Error", new { code = 401 });

        if (resp.StatusCode == System.Net.HttpStatusCode.NotFound)
            return RedirectToAction("Status", "Error", new { code = 404 });

        resp.EnsureSuccessStatusCode();
        var vm = await resp.Content.ReadFromJsonAsync<CandidateJoinVm>()
                 ?? new CandidateJoinVm("", "", DateTime.UtcNow);

        return View(vm);
    }
}

public record CandidateJoinVm(string CandidateName, string InterviewTitle, DateTime StartsUtc);
