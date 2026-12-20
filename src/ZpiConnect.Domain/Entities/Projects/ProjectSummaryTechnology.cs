namespace ZpiConnect.Domain.Entities.Projects;

public class ProjectSummaryTechnology
{
    public int SummaryId { get; set; }
    public int TechnologyId { get; set; }

    public ProjectSummary Summary { get; set; } = null!;
    public Technology Technology { get; set; } = null!;
}
