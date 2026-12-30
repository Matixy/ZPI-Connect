namespace ZpiConnect.BusinessLogic.DTOs.Editions;

/// <summary>
/// Obiekt danych edycji ZPI przekazywany z warstwy logiki do warstwy prezentacji.
/// </summary>
public class ZpiEditionViewDto
{
    /// <summary>
    /// Identyfikator edycji ZPI.
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// Rok akademicki edycji (np. "2026/2027").
    /// </summary>
    public required string AcademicYear { get; init; }

    /// <summary>
    /// Termin graniczny materiałów (UTC).
    /// </summary>
    public required DateTimeOffset MaterialsDeadline { get; init; }

    /// <summary>
    /// Termin graniczny ocen (UTC).
    /// </summary>
    public required DateTimeOffset GradesDeadline { get; init; }

    /// <summary>
    /// Informacja, czy edycja może być modyfikowana (false dla archiwalnych edycji po terminie ocen).
    /// </summary>
    public required bool IsEditable { get; init; }
}
