using Microsoft.AspNetCore.Mvc;

namespace Interview.Mvc.Controllers;

public class ErrorController : Controller
{
    [HttpGet("/Error/Status")]
    public IActionResult Status(int code)
    {
        return code switch
        {
            401 => View("401"),
            403 => View("403"),
            404 => View("404"),
            _ => View("Generic", code)
        };
    }
}
