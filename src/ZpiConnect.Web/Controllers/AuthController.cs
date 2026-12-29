using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using ZpiConnect.BusinessLogic.Services.Interfaces;
using ZpiConnect.Web.Infrastructure;

namespace ZpiConnect.Web.Controllers;

/// <summary>
/// Kontroler obsługujący symulację logowania uczelnianego (Mock SSO) i zarządzanie sesją użytkownika.
/// </summary>
public class AuthController : Controller
{
    private readonly IMockAuthService _mockAuthService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    /// <summary>
    /// Tworzy instancję kontrolera uwierzytelniania Mock SSO.
    /// </summary>
    /// <param name="mockAuthService">Serwis uwierzytelniania testowego.</param>
    /// <param name="localizer">Lokalizator zasobów PL/EN.</param>
    public AuthController(IMockAuthService mockAuthService, IStringLocalizer<SharedResource> localizer)
    {
        _mockAuthService = mockAuthService;
        _localizer = localizer;
    }

    /// <summary>
    /// Wyświetla ekran wyboru konta testowego (Mock SSO).
    /// </summary>
    /// <param name="returnUrl">Opcjonalny lokalny adres powrotu po zalogowaniu.</param>
    [HttpGet]
    public async Task<IActionResult> MockLogin(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        ViewBag.CurrentSession = HttpContext.Session.GetUserSession();

        var accounts = await _mockAuthService.GetAvailableAccountsAsync();
        return View(accounts);
    }

    /// <summary>
    /// Tworzy sesję dla wybranego konta testowego i synchronizuje preferowany język z bazą.
    /// </summary>
    /// <param name="userId">Identyfikator wybranego użytkownika.</param>
    /// <param name="returnUrl">Opcjonalny lokalny adres powrotu po zalogowaniu.</param>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MockLogin(int userId, string? returnUrl = null)
    {
        var result = await _mockAuthService.SignInAsync(userId);
        if (!result.IsSuccess || result.Data is null)
        {
            TempData["SnackbarError"] = _localizer["Auth_InvalidAccount"].Value;
            return RedirectToAction(nameof(MockLogin), new { returnUrl });
        }

        HttpContext.Session.SetUserSession(result.Data);
        CultureHelper.ApplyLanguageCookie(Response, result.Data.InterfaceLanguage);
        TempData["SnackbarMessage"] = string.Format(_localizer["Auth_SignedInSuccess"].Value, result.Data.FullName);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        // TODO [T-5]: Po dodaniu HomeController zmienić na RedirectToAction("Index", "Home").
        return RedirectToAction(nameof(MockLogin));
    }

    /// <summary>
    /// Kończy bieżącą sesję użytkownika i wraca do ekranu wyboru konta.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.ClearUserSession();
        TempData["SnackbarMessage"] = _localizer["Auth_SignedOutSuccess"].Value;
        return RedirectToAction(nameof(MockLogin));
    }
}
