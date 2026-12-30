namespace ZpiConnect.BusinessLogic.DTOs.Editions;

/// <summary>
/// Dane wejściowe z formularza modyfikacji istniejącej edycji ZPI (rok akademicki jest niemodyfikowalny).
/// </summary>
public class ZpiEditionUpdateDto
{
    /// <summary>
    /// Identyfikator modyfikowanej edycji ZPI.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Nowy termin graniczny materiałów w lokalnym polskim czasie.
    /// </summary>
    public DateTime? MaterialsDeadline { get; init; }

    /// <summary>
    /// Nowy termin graniczny ocen w lokalnym polskim czasie.
    /// </summary>
    public DateTime? GradesDeadline { get; init; }
}
