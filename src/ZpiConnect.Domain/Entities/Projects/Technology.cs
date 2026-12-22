namespace ZpiConnect.Domain.Entities.Projects;

/// <summary>
/// Reprezentuje technologię ze słownika technologii używanych w projektach.
/// </summary>
public class Technology
{
    /// <summary>Unikalny identyfikator technologii.</summary>
    public int Id { get; set; }
    /// <summary>Unikalna nazwa technologii, na przykład "React" lub "PostgreSQL".</summary>
    public required string Name { get; set; }

    /// <summary>Powiązania technologii z fiszkami projektowymi.</summary>
    public ICollection<ProjectSummaryTechnology> SummaryTechnologies { get; set; }
        = new List<ProjectSummaryTechnology>();
}
