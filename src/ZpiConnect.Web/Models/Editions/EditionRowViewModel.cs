namespace ZpiConnect.Web.Models.Editions;

/// <summary>
/// Pojedynczy wiersz tabeli edycji ZPI ze sformatowanymi datami w polskiej strefie czasowej.
/// </summary>
public class EditionRowViewModel
{
    /// <summary>
    /// Identyfikator edycji ZPI.
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// Rok akademicki edycji.
    /// </summary>
    public required string AcademicYear { get; init; }

    /// <summary>
    /// Termin graniczny materiałów (format yyyy-MM-dd HH:mm).
    /// </summary>
    public required DateTimeOffset MaterialsDeadline { get; init; }

    /// <summary>
    /// Termin graniczny ocen (format yyyy-MM-dd HH:mm).
    /// </summary>
    public required DateTimeOffset GradesDeadline { get; init; }

    /// <summary>
    /// Określa, czy wiersz posiada aktywny przycisk Edytuj.
    /// </summary>
    public required bool IsEditable { get; init; }
}
