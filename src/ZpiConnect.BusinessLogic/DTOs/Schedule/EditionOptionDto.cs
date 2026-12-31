namespace ZpiConnect.BusinessLogic.DTOs.Schedule;

/// <summary>
/// Pozycja listy rozwijanej wyboru edycji ZPI w modalu zmiany harmonogramu.
/// </summary>
public class EditionOptionDto
{
    /// <summary>
    /// Identyfikator edycji ZPI
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// Rok akademicki
    /// </summary>
    public required string AcademicYear { get; init; }
}
