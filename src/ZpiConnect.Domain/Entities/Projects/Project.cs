namespace ZpiConnect.Domain.Entities.Projects;

/// <summary>
/// Reprezentuje projekt inżynierski realizowany przez zespół projektowy.
/// </summary>
public class Project
{
    /// <summary>Unikalny identyfikator projektu.</summary>
    public int Id { get; set; }
    /// <summary>Identyfikator zespołu realizującego projekt.</summary>
    public int TeamId { get; set; }
    /// <summary>Temat projektu.</summary>
    public required string Topic { get; set; }

    /// <summary>Zespół projektowy przypisany do tego projektu.</summary>
    public ProjectTeam Team { get; set; } = null!;
    /// <summary>Lista materiałów projektowych przesłanych dla projektu.</summary>
    public ICollection<ProjectMaterial> Materials { get; set; } = new List<ProjectMaterial>();
}
