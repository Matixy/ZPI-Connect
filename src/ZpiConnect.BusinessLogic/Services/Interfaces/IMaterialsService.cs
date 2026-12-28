using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.DTOs.Materials;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.BusinessLogic.Services.Interfaces;

/// <summary>
/// Interfejs serwisu realizującego przypadek użycia odczytu materiałów projektowych.
/// </summary>
public interface IMaterialsService
{
    /// <summary>
    /// Ustala widok startowy modułu materiałów zależnie od roli zalogowanego użytkownika.
    /// </summary>
    /// <param name="currentUser">Kontekst zalogowanego użytkownika wraz z jego rolami.</param>
    /// <returns>Dane do przekierowania członka zespołu lub lista projektów dla opiekuna i komisji.</returns>
    Task<OperationResult<ProjectListSiteDto>> GetProjectsEntryAsync(UserContextDto currentUser);

    /// <summary>
    /// Pobiera zestawienie wszystkich trzech materiałów wybranego projektu wraz z uprawnieniami do akcji.
    /// </summary>
    /// <param name="currentUser">Kontekst zalogowanego użytkownika.</param>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <returns>Dane ekranu materiałów projektu lub status błędu w razie braku dostępu.</returns>
    Task<OperationResult<ProjectMaterialsDto>> GetProjectMaterialsAsync(UserContextDto currentUser, int projectId);

    /// <summary>
    /// Pobiera szczegółową treść dwujęzycznej fiszki projektowej wraz z listą technologii.
    /// </summary>
    /// <param name="currentUser">Kontekst zalogowanego użytkownika.</param>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <returns>Dane podglądu fiszki projektowej lub status błędu.</returns>
    Task<OperationResult<ProjectSummaryViewDto>> GetProjectSummaryAsync(UserContextDto currentUser, int projectId);

    /// <summary>
    /// Pobiera metadane pliku plakatu projektowego lub prezentacji multimedialnej do wyświetlenia w podglądzie.
    /// </summary>
    /// <param name="currentUser">Kontekst zalogowanego użytkownika.</param>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <param name="materialType">Rodzaj materiału plikowego (plakat lub prezentacja).</param>
    /// <returns>Metadane wybranego materiału plikowego lub status błędu.</returns>
    Task<OperationResult<ProjectFileViewDto>> GetProjectFileDetailsAsync(UserContextDto currentUser, int projectId, MaterialType materialType);

    /// <summary>
    /// Przygotowuje zawartość binarną wybranego materiału projektowego do podglądu lub pobrania.
    /// </summary>
    /// <param name="currentUser">Kontekst zalogowanego użytkownika.</param>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <param name="materialType">Rodzaj materiału do pobrania.</param>
    /// <param name="contentRootPath">Ścieżka katalogu głównego aplikacji webowej służąca do odczytu plików.</param>
    /// <returns>Zawartość pliku wraz z typem i nazwą lub status błędu.</returns>
    Task<OperationResult<FileContentDto>> PrepareDownloadAsync(UserContextDto currentUser, int projectId, MaterialType materialType, string contentRootPath);
}
