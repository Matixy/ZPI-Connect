using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.BusinessLogic.Services.Strategies;

/// <summary>
/// Strategia odczytu i konfiguracji widoku harmonogramu zależna od roli użytkownika.
/// </summary>
public interface IScheduleAccessStrategy
{
    /// <summary>
    /// Określa, czy dana strategia obsługuje rolę zalogowanego użytkownika.
    /// </summary>
    /// <param name="user">Kontekst zalogowanego użytkownika.</param>
    bool CanHandle(UserContextDto user);

    /// <summary>
    /// Informacja, czy użytkownik widzi przycisk przejścia do edycji harmonogramu.
    /// </summary>
    bool CanEditSchedule { get; }

    /// <summary>
    /// Informacja, czy tabela harmonogramu powinna wyświetlać kolumny Zespół i Temat projektu.
    /// </summary>
    bool ShowTeamAndTopicColumns { get; }

    /// <summary>
    /// Pobiera terminy pokazów przefiltrowane zgodnie z uprawnieniami obsługiwanej roli.
    /// </summary>
    /// <param name="editionId">Identyfikator wybranej edycji ZPI.</param>
    /// <param name="userId">Identyfikator zalogowanego użytkownika.</param>
    /// <param name="scheduleRepository">Repozytorium harmonogramu.</param>
    Task<List<PresentationSlot>> LoadSlotsAsync(
        int editionId,
        int userId,
        IScheduleRepository scheduleRepository);
}
