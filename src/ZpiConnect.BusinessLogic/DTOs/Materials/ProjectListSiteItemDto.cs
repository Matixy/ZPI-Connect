namespace ZpiConnect.BusinessLogic.DTOs.Materials;

/// <summary>
/// Pojedynczy element reprezentujący projekt na liście dostępnych projektów.
/// </summary>
public class ProjectListSiteItemDto
{
    /// <summary>Identyfikator projektu.</summary>
    public int ProjectId { get; set; }
    /// <summary>Temat realizowanego projektu.</summary>
    public required string Topic { get; set; }
    /// <summary>Nazwa zespołu projektowego.</summary>
    public required string TeamName { get; set; }
    /// <summary>Rok akademicki edycji ZPI.</summary>
    public required string AcademicYear { get; set; }
}
