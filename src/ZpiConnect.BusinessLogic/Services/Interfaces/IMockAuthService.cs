using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.BusinessLogic.Services.Interfaces;

/// <summary>
/// Interfejs serwisu obsługującego symulowane logowanie uczelniane (Mock SSO) oraz zapis języka interfejsu.
/// </summary>
public interface IMockAuthService
{
    /// <summary>
    /// Pobiera listę kont testowych dostępnych do wyboru na ekranie Mock SSO.
    /// </summary>
    /// <returns>Lista kont testowych z przypisanymi rolami.</returns>
    Task<List<MockAccountDto>> GetAvailableAccountsAsync();

    /// <summary>
    /// Weryfikuje wybrane konto testowe i buduje dane sesji użytkownika.
    /// </summary>
    /// <param name="userId">Identyfikator wybranego użytkownika.</param>
    /// <returns>Wynik operacji z obiektem sesji lub błędem (NotFound / ValidationFailed).</returns>
    Task<OperationResult<UserSessionDto>> SignInAsync(int userId);

    /// <summary>
    /// Zapisuje preferencję języka interfejsu wybranego użytkownika w bazie danych.
    /// </summary>
    /// <param name="userId">Identyfikator zalogowanego użytkownika.</param>
    /// <param name="language">Wybrana wersja językowa interfejsu.</param>
    /// <returns>Wynik operacji informujący o powodzeniu zapisu.</returns>
    Task<OperationResult<bool>> ChangeLanguageAsync(int userId, InterfaceLanguage language);
}
