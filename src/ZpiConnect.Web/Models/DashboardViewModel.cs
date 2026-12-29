using ZpiConnect.Web.Infrastructure.Navigation;

namespace ZpiConnect.Web.Models;

/// <summary>
/// Model widoku głównego Pulpitu dostosowanego do roli zalogowanego użytkownika.
/// </summary>
public class DashboardViewModel
{
    /// <summary>Rok akademicki aktywnej edycji ZPI (lub null, jeśli brak edycji).</summary>
    public string? ActiveAcademicYear { get; init; }
    /// <summary>Sformatowany termin graniczny materiałów w lokalnej strefie czasowej Polski.</summary>
    public string? FormattedMaterialsDeadline { get; init; }
    /// <summary>Karty modułów przypisane do roli bieżącego użytkownika.</summary>
    public IReadOnlyList<DashboardCardModel> Cards { get; init; } = [];
}
