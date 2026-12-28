namespace ZpiConnect.BusinessLogic.DTOs.Materials;

/// <summary>
/// Model danych dla widoku podglądu dwujęzycznej fiszki projektowej oraz generowania dokumentu PDF.
/// </summary>
public class ProjectSummaryViewDto
{
    /// <summary>Identyfikator projektu.</summary>
    public int ProjectId { get; set; }
    /// <summary>Temat projektu.</summary>
    public required string ProjectTopic { get; set; }
    /// <summary>Nazwa zespołu projektowego.</summary>
    public required string TeamName { get; set; }
    /// <summary>Rok akademicki edycji ZPI.</summary>
    public required string AcademicYear { get; set; }
    /// <summary>Data i godzina ostatniej aktualizacji fiszki.</summary>
    public DateTimeOffset UploadedAt { get; set; }

    /// <summary>Założenia projektu w języku polskim.</summary>
    public required string AssumptionsPl { get; set; }
    /// <summary>Założenia projektu w języku angielskim.</summary>
    public required string AssumptionsEn { get; set; }
    /// <summary>Cele projektu w języku polskim.</summary>
    public required string ObjectivesPl { get; set; }
    /// <summary>Cele projektu w języku angielskim.</summary>
    public required string ObjectivesEn { get; set; }
    /// <summary>Rezultaty projektu w języku polskim.</summary>
    public required string ResultsPl { get; set; }
    /// <summary>Rezultaty projektu w języku angielskim.</summary>
    public required string ResultsEn { get; set; }

    /// <summary>Posortowana alfabetycznie lista nazw technologii przypisanych do fiszki.</summary>
    public List<string> Technologies { get; set; } = new();
}