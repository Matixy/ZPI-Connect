namespace ZpiConnect.Web.Models.Editions;

/// <summary>
/// Model widoku listy edycji ZPI z opcjonalnym otwartym oknem modalnym formularza.
/// </summary>
public class EditionsIndexViewModel
{
    /// <summary>
    /// Lista wszystkich edycji ZPI do wyświetlenia w tabeli.
    /// </summary>
    public IReadOnlyList<EditionRowViewModel> Editions { get; init; } = [];

    /// <summary>
    /// Dane modala formularza lub null, jeśli modal jest zamknięty.
    /// </summary>
    public EditionFormModalViewModel? ActiveModal { get; init; }
}
