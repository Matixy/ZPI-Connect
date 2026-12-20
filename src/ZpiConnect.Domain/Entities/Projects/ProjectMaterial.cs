using ZpiConnect.Domain.Enums;
namespace ZpiConnect.Domain.Entities.Projects;

public abstract class ProjectMaterial
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public MaterialType MaterialType { get; set; }
    public DateTimeOffset UploadedAt { get; set; }

    public Project Project { get; set; } = null!;
}