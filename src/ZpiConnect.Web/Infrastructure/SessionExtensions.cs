using System.Text.Json;
using ZpiConnect.BusinessLogic.DTOs.Common;

namespace ZpiConnect.Web.Infrastructure;

/// <summary>
/// Metody rozszerzające ISession do bezpiecznego zapisu i odczytu sesji użytkownika Mock SSO.
/// </summary>
public static class SessionExtensions
{
    private const string UserSessionKey = "ZpiConnect.UserSession";

    /// <summary>
    /// Zapisuje obiekt sesji użytkownika w pamięci sesji HTTP w formacie JSON.
    /// </summary>
    /// <param name="session">Bieżąca sesja HTTP.</param>
    /// <param name="userSession">Dane zalogowanego użytkownika.</param>
    public static void SetUserSession(this ISession session, UserSessionDto userSession)
    {
        session.SetString(UserSessionKey, JsonSerializer.Serialize(userSession));
    }

    /// <summary>
    /// Odczytuje obiekt sesji użytkownika z sesji HTTP.
    /// </summary>
    /// <param name="session">Bieżąca sesja HTTP.</param>
    /// <returns>Dane zalogowanego użytkownika lub null, jeśli sesja nie istnieje.</returns>
    public static UserSessionDto? GetUserSession(this ISession session)
    {
        var json = session.GetString(UserSessionKey);
        return string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<UserSessionDto>(json);
    }

    /// <summary>
    /// Usuwa dane zalogowanego użytkownika z sesji HTTP.
    /// </summary>
    /// <param name="session">Bieżąca sesja HTTP.</param>
    public static void ClearUserSession(this ISession session)
    {
        session.Remove(UserSessionKey);
    }
}
