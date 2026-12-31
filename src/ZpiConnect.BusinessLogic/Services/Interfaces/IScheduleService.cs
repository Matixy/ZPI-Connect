using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.DTOs.Schedule;

namespace ZpiConnect.BusinessLogic.Services.Interfaces;

/// <summary>
/// Interfejs serwisu obsługującego przypadek użycia R odczyt harmonogramu.
/// </summary>
public interface IScheduleService
{
    /// <summary>
    /// Pobiera widok harmonogramu wydarzenia dla wybranej (lub domyślnej aktywnej) edycji ZPI i roli użytkownika.
    /// </summary>
    /// <param name="user">Kontekst zalogowanego użytkownika.</param>
    /// <param name="editionId">Opcjonalny identyfikator edycji ZPI (null = domyślna aktywna edycja).</param>
    /// <returns>Wynik operacji z widokiem harmonogramu lub błędem (Forbidden / NotFound).</returns>
    Task<OperationResult<ScheduleViewDto>> GetScheduleAsync(UserContextDto user, int? editionId = null);
}
