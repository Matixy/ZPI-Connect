using ZpiConnect.Domain.Entities.Users;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.DataAccess.Repositories.Interfaces;

/// <summary>
/// Interfejs repozytorium zapewniający dostęp do użytkowników systemu oraz ich ról.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Pobiera wszystkich użytkowników wraz z przypisanymi rolami (na potrzeby wyboru konta Mock SSO).
    /// </summary>
    /// <returns>Lista użytkowników posortowana według nazwiska i imienia.</returns>
    Task<List<User>> GetAllWithRolesAsync();

    /// <summary>
    /// Pobiera pojedynczego użytkownika po identyfikatorze wraz z rolami i danymi członka zespołu.
    /// </summary>
    /// <param name="userId">Identyfikator użytkownika.</param>
    /// <returns>Użytkownik z załadowanymi relacjami lub wartość null, jeśli użytkownik nie istnieje.</returns>
    Task<User?> GetByIdWithRolesAsync(int userId);

    /// <summary>
    /// Aktualizuje i zapisuje w bazie danych preferowany język interfejsu użytkownika.
    /// </summary>
    /// <param name="userId">Identyfikator użytkownika.</param>
    /// <param name="language">Nowa wersja językowa interfejsu.</param>
    /// <returns>True, jeśli użytkownik został znaleziony i zaktualizowany; w przeciwnym razie false.</returns>
    Task<bool> UpdateInterfaceLanguageAsync(int userId, InterfaceLanguage language);
}
