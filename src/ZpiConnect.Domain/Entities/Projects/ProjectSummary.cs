using ZpiConnect.Domain.ValueObjects;
namespace ZpiConnect.Domain.Entities.Projects;

/// <summary>
/// Reprezentuje dwujęzyczną fiszkę projektową z założeniami, celami, rezultatami i technologiami.
/// </summary>
public class ProjectSummary : ProjectMaterial
{
    /// <summary>Założenia projektu w wersji polskiej i angielskiej.</summary>
    public required LocalizedText Assumptions { get; set; }
    /// <summary>Cele projektu w wersji polskiej i angielskiej.</summary>
    public required LocalizedText Objectives { get; set; }
    /// <summary>Rezultaty projektu w wersji polskiej i angielskiej.</summary>
    public required LocalizedText Results { get; set; }

    /// <summary>Lista technologii przypisanych do fiszki projektowej.</summary>
    public ICollection<ProjectSummaryTechnology> SummaryTechnologies { get; set; }
        = new List<ProjectSummaryTechnology>();
}
