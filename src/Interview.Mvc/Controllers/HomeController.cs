using Microsoft.AspNetCore.Mvc;

namespace Interview.Mvc.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewBag.ApiUrl = "https://localhost:7173/swagger";
        return View();
    }
}
