namespace ZpiConnect.BusinessLogic.DTOs.Editions;

/// <summary>
/// Dane wejściowe z formularza tworzenia nowej edycji ZPI.
/// Daty przekazywane są jako tekst, aby walidacja formatu odbywała się po zatwierdzeniu.
/// </summary>
public class ZpiEditionCreateDto
{
    /// <summary>
    /// Unikalny rok akademicki nowej edycji ZPI
    /// </summary>
    public string? AcademicYear { get; init; }

    /// <summary>
    /// Termin graniczny materiałów w lokalnym polskim czasie
    /// </summary>
    public DateTime? MaterialsDeadline { get; init; }

    /// <summary>
    /// Termin graniczny ocen w lokalnym polskim czasie
    /// </summary>
    public DateTime? GradesDeadline { get; init; }
}
