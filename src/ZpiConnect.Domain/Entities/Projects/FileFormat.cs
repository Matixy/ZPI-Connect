namespace ZpiConnect.Domain.Entities.Projects;

public class FileFormat
{
    public int Id { get; set; }
    public required string Extension { get; set; }
    public double MaxSizeMb { get; set; }

    public ICollection<ProjectFile> ProjectFiles { get; set; } = new List<ProjectFile>();
}
