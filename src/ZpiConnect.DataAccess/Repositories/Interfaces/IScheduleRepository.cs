using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.DataAccess.Repositories.Interfaces;

/// <summary>
/// Interfejs repozytorium zapewniający odczyt terminów pokazów z harmonogramu ZPI-Day.
/// </summary>
public interface IScheduleRepository
{
    /// <summary>
    /// Pobiera wszystkie terminy pokazów w wybranej edycji ZPI (dla Organizatora ZPI).
    /// </summary>
    /// <param name="editionId">Identyfikator edycji ZPI.</param>
    /// <returns>Posortowana lista terminów z salami, zespołami, projektami i komisją.</returns>
    Task<List<PresentationSlot>> GetSlotsForOrganizerAsync(int editionId);

    /// <summary>
    /// Pobiera terminy pokazów przypisane do zespołu zalogowanego studenta w wybranej edycji ZPI.
    /// </summary>
    /// <param name="editionId">Identyfikator edycji ZPI.</param>
    /// <param name="userId">Identyfikator zalogowanego studenta.</param>
    /// <returns>Lista terminów przypisanych do zespołu studenta.</returns>
    Task<List<PresentationSlot>> GetSlotsForTeamMemberAsync(int editionId, int userId);

    /// <summary>
    /// Pobiera terminy pokazów, w których zalogowany członek lub przewodniczący komisji ocenia projekt.
    /// </summary>
    /// <param name="editionId">Identyfikator edycji ZPI.</param>
    /// <param name="userId">Identyfikator zalogowanego członka lub przewodniczącego komisji.</param>
    /// <returns>Lista przypisanych terminów pokazów.</returns>
    Task<List<PresentationSlot>> GetSlotsForCommissionMemberAsync(int editionId, int userId);
}
