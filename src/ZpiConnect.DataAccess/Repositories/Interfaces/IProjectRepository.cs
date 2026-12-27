using ZpiConnect.Domain.Entities.Events;
using ZpiConnect.Domain.Entities.Projects;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.DataAccess.Repositories.Interfaces;

/// <summary>
/// Interfejs repozytorium zapewniający dostęp do projektów, ich materiałów oraz aktywnej edycji ZPI.
/// </summary>
public interface IProjectRepository
{
    /// <summary>
    /// Pobiera projekt przypisany do studenta będącego członkiem zespołu projektowego.
    /// </summary>
    /// <param name="userId">Identyfikator zalogowanego użytkownika.</param>
    /// <returns>Projekt studenta lub wartość null, jeśli student nie należy do żadnego zespołu z projektem.</returns>
    Task<Project?> GetProjectForTeamMemberAsync(int userId);

    /// <summary>
    /// Pobiera listę projektów nadzorowanych przez opiekuna w wybranej edycji ZPI.
    /// </summary>
    /// <param name="userId">Identyfikator zalogowanego opiekuna.</param>
    /// <param name="editionId">Identyfikator edycji ZPI.</param>
    /// <returns>Lista projektów posortowana według nazwy zespołu.</returns>
    Task<List<Project>> GetProjectsForSupervisorAsync(int userId, int editionId);

    /// <summary>
    /// Pobiera listę projektów przypisanych członkowi komisji w harmonogramie wybranej edycji ZPI.
    /// </summary>
    /// <param name="userId">Identyfikator zalogowanego członka komisji.</param>
    /// <param name="editionId">Identyfikator edycji ZPI.</param>
    /// <returns>Lista projektów posortowana według nazwy zespołu.</returns>
    Task<List<Project>> GetProjectsForCommissionMemberAsync(int userId, int editionId);

    /// <summary>
    /// Pobiera projekt wraz z zespołem, edycją ZPI, materiałami oraz danymi osób uprawnionych do podglądu.
    /// </summary>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <returns>Projekt z załadowanymi relacjami lub wartość null, jeśli projekt nie istnieje.</returns>
    Task<Project?> GetProjectByIdWithMaterialsAsync(int projectId);

    /// <summary>
    /// Pobiera plikowy materiał projektowy (plakat lub prezentację) wraz z jego formatem pliku.
    /// </summary>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <param name="materialType">Rodzaj materiału projektowego do odczytania.</param>
    /// <returns>Plik projektowy lub wartość null, jeśli dany materiał nie został jeszcze przesłany.</returns>
    Task<ProjectFile?> GetFileMaterialAsync(int projectId, MaterialType materialType);

    /// <summary>
    /// Pobiera najnowszą aktywną edycję kursu ZPI.
    /// </summary>
    /// <returns>Aktywna edycja ZPI lub wartość null, jeśli w bazie nie ma żadnej edycji.</returns>
    Task<ZpiEdition?> GetActiveEditionAsync();
}
