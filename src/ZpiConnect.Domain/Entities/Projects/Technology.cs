namespace ZpiConnect.Domain.Entities.Projects;

public class Technology
{
    public int Id { get; set; }
    public required string Name { get; set; }

    public ICollection<ProjectSummaryTechnology> SummaryTechnologies { get; set; }
        = new List<ProjectSummaryTechnology>();
}
