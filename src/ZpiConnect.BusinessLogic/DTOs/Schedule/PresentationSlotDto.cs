namespace ZpiConnect.BusinessLogic.DTOs.Schedule;

/// <summary>
/// Dane pojedynczego wiersza harmonogramu wydarzenia ZPI-Day.
/// </summary>
public class PresentationSlotDto
{
    /// <summary>
    /// Identyfikator terminu pokazu.
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// Data i godzina rozpoczęcia pokazu (UTC).
    /// </summary>
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// Data i godzina zakończenia pokazu (UTC).
    /// </summary>
    public required DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// Sformatowane oznaczenie sali.
    /// </summary>
    public required string RoomDisplay { get; init; }

    /// <summary>
    /// Nazwa zespołu projektowego.
    /// </summary>
    public string? TeamName { get; init; }

    /// <summary>
    /// Temat projektu realizowanego przez zespół lub null.
    /// </summary>
    public string? ProjectTopic { get; init; }

    /// <summary>
    /// Lista członków komisji przypisanych do pokazu format "I. Nazwisko".
    /// </summary>
    public IReadOnlyList<string> JuryMembers { get; init; } = [];
}
