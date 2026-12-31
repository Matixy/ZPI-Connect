namespace ZpiConnect.Web.Models.Schedule;

/// <summary>
/// Pojedynczy wiersz tabeli harmonogramu z datami przeliczonymi na polsksą trefę czasową.
/// </summary>
public class ScheduleSlotRowViewModel
{
    /// <summary>
    /// Identyfikator terminu pokazu.
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// Data i godzina rozpoczęcia pokazu (Polski czas).
    /// </summary>
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// Data i godzina zakończenia pokazu (Polski czas)
    /// </summary>
    public required DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// Oznaczenie budynku i sali
    /// </summary>
    public required string RoomDisplay { get; init; }

    /// <summary>
    /// Nazwa zespołu lub null, gdy termin nie ma jeszcze przypisanego zespołu.
    /// </summary>
    public string? TeamName { get; init; }

    /// <summary>Temat projektu lub null.</summary>
    public string? ProjectTopic { get; init; }

    /// <summary>
    /// Lista członków komisji przypisanych do pokazu.
    /// </summary>
    public IReadOnlyList<string> JuryMembers { get; init; } = [];
}
