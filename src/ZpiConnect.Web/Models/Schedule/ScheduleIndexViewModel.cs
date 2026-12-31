using ZpiConnect.BusinessLogic.DTOs.Schedule;

namespace ZpiConnect.Web.Models.Schedule;

/// <summary>
/// Model głównego widoku harmonogramu wydarzenia ZPI-Day.
/// </summary>
public class ScheduleIndexViewModel
{
    /// <summary>
    /// Aktualnie wybrana edycja ZPI lub null, gdy brak edycji w bazie.
    /// </summary>
    public EditionOptionDto? SelectedEdition { get; init; }

    /// <summary>
    /// Lista terminów pokazów przefiltrowana dla bieżącej roli.
    /// </summary>
    public IReadOnlyList<ScheduleSlotRowViewModel> Slots { get; init; } = [];

    /// <summary>
    /// Czy wyświetlić przycisk Edytuj harmonogram (wyłącznie dla roli organizator ZPI).
    /// </summary>
    public required bool CanEditSchedule { get; init; }

    /// <summary>
    /// Czy pokazać kolumny Zespół oraz Temat projektu (false dla Członka zespołu).
    /// </summary>
    public required bool ShowTeamAndTopicColumns { get; init; }

    /// <summary>
    /// Czy użytkownik może otworzyć modal wyboru edycji (istnieje co najmniej 1 edycja).
    /// </summary>
    public required bool HasEditions { get; init; }

    /// <summary>
    /// Model otwartego modala wyboru edycji lub null, jeśli modal jest zamknięty.
    /// </summary>
    public SelectEditionModalViewModel? SelectEditionModal { get; init; }
}
