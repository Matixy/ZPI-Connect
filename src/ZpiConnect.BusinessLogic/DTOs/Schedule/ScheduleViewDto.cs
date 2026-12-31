namespace ZpiConnect.BusinessLogic.DTOs.Schedule;

/// <summary>
/// Obiekt widoku harmonogramu dostosowany do roli zalogowanego użytkownika.
/// </summary>
public class ScheduleViewDto
{
    /// <summary>
    /// Aktualnie wybrana edycja ZPI lub null, jeśli w bazie nie ma żadnej edycji.
    /// </summary>
    public EditionOptionDto? SelectedEdition { get; init; }

    /// <summary>
    /// Lista wszystkich edycji dostępnych w modalu Zmień edycję.
    /// </summary>
    public IReadOnlyList<EditionOptionDto> AvailableEditions { get; init; } = [];

    /// <summary>
    /// Lista terminów pokazów widocznych dla bieżącej roli.
    /// </summary>
    public IReadOnlyList<PresentationSlotDto> Slots { get; init; } = [];

    /// <summary>
    /// Określa, czy wyświetlić przycisk Edytuj harmonogram (wyłącznie dla Organizatora ZPI).
    /// </summary>
    public required bool CanEditSchedule { get; init; }

    /// <summary>
    /// Określa, czy tabela zawiera kolumny Zespół i Temat projektu (false dla Członka zespołu).
    /// </summary>
    public required bool ShowTeamAndTopicColumns { get; init; }
}
