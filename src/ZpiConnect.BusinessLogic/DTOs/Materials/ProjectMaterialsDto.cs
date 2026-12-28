namespace ZpiConnect.BusinessLogic.DTOs.Materials;

/// <summary>
/// Model danych dla ekranu materiałów wybranego projektu zawierający statusy fiszki, plakatu i prezentacji.
/// </summary>
public class ProjectMaterialsDto
{
    /// <summary>Identyfikator projektu.</summary>
    public int ProjectId { get; set; }
    /// <summary>Temat projektu.</summary>
    public required string ProjectTopic { get; set; }
    /// <summary>Nazwa zespołu realizującego projekt.</summary>
    public required string TeamName { get; set; }
    /// <summary>Rok akademicki edycji ZPI, do której należy projekt.</summary>
    public required string AcademicYear { get; set; }

    /// <summary>Określa, czy użytkownik może edytować materiały (tylko członek zespołu).</summary>
    public bool CanEdit { get; set; }
    /// <summary>Określa, czy wyświetlić przycisk powrotu do listy projektów (opiekun lub komisja).</summary>
    public bool CanReturnToList { get; set; }

    /// <summary>Informacja, czy projekt ma już utworzoną fiszkę projektową.</summary>
    public bool HasSummary { get; set; }
    /// <summary>Data ostatniego zapisania fiszki projektowej.</summary>
    public DateTimeOffset? SummaryUploadedAt { get; set; }

    /// <summary>Informacja, czy projekt ma wgrany plakat projektowy.</summary>
    public bool HasPoster { get; set; }
    /// <summary>Nazwa pliku plakatu projektowego.</summary>
    public string? PosterFileName { get; set; }
    /// <summary>Rozmiar pliku plakatu w megabajtach.</summary>
    public double? PosterSizeMb { get; set; }
    /// <summary>Data wgrania pliku plakatu projektowego.</summary>
    public DateTimeOffset? PosterUploadedAt { get; set; }

    /// <summary>Informacja, czy projekt ma wgraną prezentację multimedialną.</summary>
    public bool HasPresentation { get; set; }
    /// <summary>Nazwa pliku prezentacji multimedialnej.</summary>
    public string? PresentationFileName { get; set; }
    /// <summary>Rozmiar pliku prezentacji w megabajtach.</summary>
    public double? PresentationSizeMb { get; set; }
    /// <summary>Data wgrania pliku prezentacji multimedialnej.</summary>
    public DateTimeOffset? PresentationUploadedAt { get; set; }
    /// <summary>Status zgody zespołu na publiczne udostępnienie prezentacji w galerii.</summary>
    public bool? PresentationShareConsent { get; set; }
}