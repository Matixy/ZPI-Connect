using Microsoft.AspNetCore.Mvc;
using ZpiConnect.Web.Infrastructure;

namespace ZpiConnect.Web.Controllers;

/// <summary>
/// Kontroler wyświetlający spójne strony błędów HTTP (404 / 403) oraz funkcji spoza zakresu prototypu.
/// </summary>
public class ErrorsController : Controller
{
    /// <summary>
    /// Wyświetla stronę 404 dla zasobu lub funkcji poza zakresem prototypu.
    /// </summary>
    [HttpGet]
    public IActionResult NotFound()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        ViewData["ErrorCode"] = StatusCodes.Status404NotFound;
        ViewData["IsForbidden"] = false;
        ViewData["HasSession"] = HttpContext.Session.GetUserSession() is not null;
        return View("NotFound");
    }

    /// <summary>
    /// Obsługuje przekierowania błędów statusu HTTP z middleware UseStatusCodePagesWithReExecute.
    /// </summary>
    /// <param name="code">Kod błędu HTTP (np. 404 lub 403).</param>
    [HttpGet]
    public IActionResult HttpError(int code = StatusCodes.Status404NotFound)
    {
        Response.StatusCode = code;
        ViewData["ErrorCode"] = code;
        ViewData["IsForbidden"] = code == StatusCodes.Status403Forbidden;
        ViewData["HasSession"] = HttpContext.Session.GetUserSession() is not null;
        return View("NotFound");
    }
}
