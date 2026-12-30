namespace ZpiConnect.Web.Models.Editions;

/// <summary>
/// Stan modala dodawania lub edycji edycji ZPI wraz z błędami walidacji przypisanymi do pól.
/// </summary>
public class EditionFormModalViewModel
{
    /// <summary>
    /// True dla trybu edycji istniejącej edycji, false dla dodawania nowej.
    /// </summary>
    public bool IsEditMode { get; init; }

    /// <summary>
    /// Identyfikator edytowanej edycji (wykorzystywany w trybie edycji).
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Wartość pola roku akademickiego.
    /// </summary>
    public string AcademicYear { get; init; } = string.Empty;

    /// <summary>
    /// Wartość tekstowa pola terminu granicznego materiałów.
    /// </summary>
    public DateTime? MaterialsDeadline { get; init; }

    /// <summary>
    /// Wartość tekstowa pola terminu granicznego ocen.
    /// </summary>
    public DateTime? GradesDeadline { get; init; }

    /// <summary>
    /// Słownik przetłumaczonych błędów walidacji przypisanych do nazw pól.
    /// </summary>
    public IReadOnlyDictionary<string, string> FieldErrors { get; init; } = new Dictionary<string, string>();
}
