using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Project.Main.Controllers;

public class Home() : Controller
{
    [HttpGet]
    [Route("[action]")]
    public IActionResult Error()
    {
        IExceptionHandlerPathFeature? exceptionHandler = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

        if (exceptionHandler != null && exceptionHandler.Error != null)
        {
            ViewBag.ErrorMessage = exceptionHandler.Error.Message;
        }

        return View();
    }
}
