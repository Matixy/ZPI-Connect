namespace ZpiConnect.BusinessLogic.DTOs.Materials;

/// <summary>
/// Dane przesyłane z formularza podczas próby utworzenia lub aktualizacji fiszki projektowej.
/// </summary>
public class ProjectSummarySaveDto
{
    /// <summary>Wprowadzone założenia projektu w języku polskim.</summary>
    public string? AssumptionsPl { get; set; }
    /// <summary>Wprowadzone założenia projektu w języku angielskim.</summary>
    public string? AssumptionsEn { get; set; }
    /// <summary>Wprowadzone cele projektu w języku polskim.</summary>
    public string? ObjectivesPl { get; set; }
    /// <summary>Wprowadzone cele projektu w języku angielskim.</summary>
    public string? ObjectivesEn { get; set; }
    /// <summary>Wprowadzone rezultaty projektu w języku polskim.</summary>
    public string? ResultsPl { get; set; }
    /// <summary>Wprowadzone rezultaty projektu w języku angielskim.</summary>
    public string? ResultsEn { get; set; }

    /// <summary>Lista nazw technologii wybranych lub wpisanych przez członka zespołu.</summary>
    public List<string> Technologies { get; set; } = new();
}
