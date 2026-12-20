namespace ZpiConnect.Domain.Entities.Projects;

public class Project
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public required string Topic { get; set; }

    public ProjectTeam Team { get; set; } = null!;
    public ICollection<ProjectMaterial> Materials { get; set; } = new List<ProjectMaterial>();
}
