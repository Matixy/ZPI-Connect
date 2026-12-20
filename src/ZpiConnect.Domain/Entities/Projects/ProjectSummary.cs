using ZpiConnect.Domain.ValueObjects;
namespace ZpiConnect.Domain.Entities.Projects;

public class ProjectSummary : ProjectMaterial
{
    public required LocalizedText Assumptions { get; set; }
    public required LocalizedText Objectives { get; set; }
    public required LocalizedText Results { get; set; }

    public ICollection<ProjectSummaryTechnology> SummaryTechnologies { get; set; }
        = new List<ProjectSummaryTechnology>();
}