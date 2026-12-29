using Microsoft.AspNetCore.Mvc;
using ZpiConnect.BusinessLogic.Services.Interfaces;
using ZpiConnect.Web.Infrastructure;

namespace ZpiConnect.Web.Controllers;

/// <summary>
/// Kontroler obsługujący przełączanie wersji językowej interfejsu (PL / EN).
/// </summary>
public class LocalizationController : Controller
{
    private readonly IMockAuthService _mockAuthService;

    /// <summary>
    /// Tworzy instancję kontrolera lokalizacji.
    /// </summary>
    /// <param name="mockAuthService">Serwis zapisujący preferencję języka w bazie.</param>
    public LocalizationController(IMockAuthService mockAuthService)
    {
        _mockAuthService = mockAuthService;
    }

    /// <summary>
    /// Zmienia język interfejsu w cookie przeglądarki oraz — jeśli użytkownik jest zalogowany — w sesji i bazie danych.
    /// </summary>
    /// <param name="culture">Kod kultury ("pl" lub "en").</param>
    /// <param name="returnUrl">Lokalny adres strony, na którą ma nastąpić przekierowanie.</param>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetLanguage(string culture, string? returnUrl = null)
    {
        var language = CultureHelper.ToInterfaceLanguage(culture);
        CultureHelper.ApplyLanguageCookie(Response, language);

        var session = HttpContext.Session.GetUserSession();
        if (session is not null)
        {
            await _mockAuthService.ChangeLanguageAsync(session.UserId, language);
            session.InterfaceLanguage = language;
            HttpContext.Session.SetUserSession(session);
        }

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("MockLogin", "Auth");
    }
}
