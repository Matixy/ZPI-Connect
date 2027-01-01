namespace ZpiConnect.BusinessLogic.DTOs.Materials;

/// <summary>
/// Model danych ładowany do formularza tworzenia lub edycji dwujęzycznej fiszki projektowej.
/// </summary>
public class ProjectSummaryEditDto
{
    /// <summary>Identyfikator projektu.</summary>
    public int ProjectId { get; init; }
    /// <summary>Temat projektu wyświetlany w nagłówku formularza.</summary>
    public required string ProjectTopic { get; init; }
    /// <summary>Określa, czy fiszka jest tworzona po raz pierwszy (true), czy edytowana (false).</summary>
    public bool IsNew { get; init; }
    /// <summary>Termin graniczny przesyłania materiałów w edycji ZPI tego projektu.</summary>
    public DateTimeOffset MaterialsDeadline { get; init; }
    /// <summary>Data ostatniej aktualizacji fiszki (null, gdy fiszka nie była jeszcze zapisana).</summary>
    public DateTimeOffset? LastUploadedAt { get; init; }

    /// <summary>Założenia projektu w języku polskim.</summary>
    public string AssumptionsPl { get; init; } = string.Empty;
    /// <summary>Założenia projektu w języku angielskim.</summary>
    public string AssumptionsEn { get; init; } = string.Empty;
    /// <summary>Cele projektu w języku polskim.</summary>
    public string ObjectivesPl { get; init; } = string.Empty;
    /// <summary>Cele projektu w języku angielskim.</summary>
    public string ObjectivesEn { get; init; } = string.Empty;
    /// <summary>Rezultaty projektu w języku polskim.</summary>
    public string ResultsPl { get; init; } = string.Empty;
    /// <summary>Rezultaty projektu w języku angielskim.</summary>
    public string ResultsEn { get; init; } = string.Empty;

    /// <summary>Lista nazw technologii aktualnie przypisanych do fiszki projektu.</summary>
    public List<string> SelectedTechnologies { get; init; } = new();
    /// <summary>Pełna lista nazw technologii ze słownika dostępna jako podpowiedzi w formularzu.</summary>
    public List<string> AvailableTechnologies { get; init; } = new();
}
