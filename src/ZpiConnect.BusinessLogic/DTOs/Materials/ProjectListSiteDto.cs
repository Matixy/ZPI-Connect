namespace ZpiConnect.BusinessLogic.DTOs.Materials;

/// <summary>
/// Model danych dla punktu wejścia do odczytu materiałów projektowych i widoku listy projektów.
/// </summary>
public class ProjectListSiteDto
{
    /// <summary>Identyfikator projektu do natychmiastowego przekierowania dla członka zespołu.</summary>
    public int? RedirectToProjectId { get; set; }
    /// <summary>Rok akademicki aktywnej edycji ZPI wyświetlany w nagłówku listy projektów.</summary>
    public string? ActiveEditionAcademicYear { get; set; }
    /// <summary>Lista projektów dostępnych dla zalogowanego opiekuna lub członka komisji.</summary>
    public List<ProjectListSiteItemDto> Projects { get; set; } = new();
}
