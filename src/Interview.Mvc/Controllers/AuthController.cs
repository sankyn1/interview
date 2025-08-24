using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace Interview.Mvc.Controllers;

[Route("[controller]/[action]")]
public class AuthController(IConfiguration cfg, IHttpClientFactory httpFactory) : Controller
{
    private HttpClient CreateApi()
    {
        var client = httpFactory.CreateClient(nameof(AuthController));
        client.BaseAddress = new Uri(cfg["Api:BaseUrl"]!);
        return client;
    }


    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password)
    {
        var api = CreateApi();
        var res = await api.PostAsJsonAsync("/api/auth/login", new { Email = email, Password = password });
        if (!res.IsSuccessStatusCode)
        {
            ViewBag.Error = "Invalid credentials.";
            return View();
        }

        var payload = await res.Content.ReadFromJsonAsync<LoginResponse>();
        // 1) Secure JWT (used by AuthCookieHandler) — HttpOnly
        Response.Cookies.Append("auth_token", payload!.Token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Expires = payload.ExpiresAt
        });

        // 2) Lightweight UI cookies for name/roles (NOT HttpOnly so Razor/JS can read)
        Response.Cookies.Append("ui_email", payload.Email, new CookieOptions
        {
            HttpOnly = false,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Expires = payload.ExpiresAt
        });
        Response.Cookies.Append("ui_roles", string.Join(",", payload.Roles ?? Array.Empty<string>()), new CookieOptions
        {
            HttpOnly = false,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Expires = payload.ExpiresAt
        });

        TempData["Message"] = "Logged in.";
        return RedirectToAction("Index", "Questions");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("auth_token");
        Response.Cookies.Delete("ui_email");
        Response.Cookies.Delete("ui_roles");
        TempData["Message"] = "Logged out.";
        return RedirectToAction("Index", "Home");
    }

    private record LoginResponse(string Token, DateTime ExpiresAt, string Email, string[] Roles);
}
