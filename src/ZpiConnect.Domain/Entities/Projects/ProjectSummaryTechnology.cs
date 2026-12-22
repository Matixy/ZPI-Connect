namespace ZpiConnect.Domain.Entities.Projects;

/// <summary>
/// Reprezentuje przypisanie technologii do konkretnej fiszki projektowej.
/// </summary>
public class ProjectSummaryTechnology
{
    /// <summary>Identyfikator fiszki projektowej.</summary>
    public int SummaryId { get; set; }
    /// <summary>Identyfikator technologii ze słownika.</summary>
    public int TechnologyId { get; set; }

    /// <summary>Fiszka projektowa wykorzystująca tę technologię.</summary>
    public ProjectSummary Summary { get; set; } = null!;
    /// <summary>Technologia przypisana do fiszki.</summary>
    public Technology Technology { get; set; } = null!;
}
