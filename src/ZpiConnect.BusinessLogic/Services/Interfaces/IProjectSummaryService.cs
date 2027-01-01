using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.DTOs.Materials;

namespace ZpiConnect.BusinessLogic.Services.Interfaces;

/// <summary>
/// Interfejs serwisu realizującego przypadek użycia CU fiszki projektowej.
/// </summary>
public interface IProjectSummaryService
{
    /// <summary>
    /// Weryfikuje uprawnienia członka zespołu i termin graniczny, a następnie przygotowuje dane formularza fiszki.
    /// </summary>
    /// <param name="currentUser">Kontekst zalogowanego użytkownika.</param>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <returns>Wynik z danymi formularza lub statusem błędu (na przykład przekroczenia terminu).</returns>
    Task<ProjectSummaryFormResult> GetSummaryForEditAsync(UserContextDto currentUser, int projectId);

    /// <summary>
    /// Waliduje dane formularza, ponownie sprawdza termin graniczny oraz tworzy lub aktualizuje fiszkę projektową.
    /// </summary>
    /// <param name="currentUser">Kontekst zalogowanego użytkownika.</param>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <param name="dto">Dane przesłane z formularza fiszki projektowej.</param>
    /// <returns>Wynik zapisu zawierający nową datę przesłania albo błędy walidacji pól lub przekroczenia terminu.</returns>
    Task<ProjectSummarySaveResult> SaveSummaryAsync(UserContextDto currentUser, int projectId, ProjectSummarySaveDto dto);
}