namespace ZpiConnect.Domain.Entities.Projects;

public class ProjectFile : ProjectMaterial
{
    public int FileFormatId { get; set; }
    public double SizeMb { get; set; }
    public required string FileName { get; set; }
    public required string FilePath { get; set; }

    public FileFormat FileFormat { get; set; } = null!;
}
