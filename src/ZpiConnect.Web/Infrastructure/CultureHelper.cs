using Microsoft.AspNetCore.Localization;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.Web.Infrastructure;

/// <summary>
/// Pomocnik mapowania między enumem InterfaceLanguage a cookie kultury ASP.NET Core.
/// </summary>
public static class CultureHelper
{
    /// <summary>
    /// Zamienia wartość InterfaceLanguage na kod kultury ("pl" lub "en").
    /// </summary>
    /// <param name="language">Wartość języka z domeny.</param>
    /// <returns>Dwuliterowy kod kultury.</returns>
    public static string ToCultureCode(InterfaceLanguage language) =>
        language == InterfaceLanguage.English ? "en" : "pl";

    /// <summary>
    /// Parsuje kod kultury ("pl" lub "en") na wartość InterfaceLanguage.
    /// </summary>
    /// <param name="cultureCode">Kod kultury z formularza.</param>
    /// <returns>Wartość InterfaceLanguage (domyślnie Polish).</returns>
    public static InterfaceLanguage ToInterfaceLanguage(string? cultureCode) =>
        string.Equals(cultureCode, "en", StringComparison.OrdinalIgnoreCase)
            ? InterfaceLanguage.English
            : InterfaceLanguage.Polish;

    /// <summary>
    /// Zapisuje wybraną kulturę w cookie przeglądarki.
    /// </summary>
    /// <param name="response">Odpowiedź HTTP.</param>
    /// <param name="language">Język do ustawienia.</param>
    public static void ApplyLanguageCookie(HttpResponse response, InterfaceLanguage language)
    {
        var cultureCode = ToCultureCode(language);
        response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(cultureCode)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true,
                HttpOnly = true,
                SameSite = SameSiteMode.Lax
            });
    }
}
