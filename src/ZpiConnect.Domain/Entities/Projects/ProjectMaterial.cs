using ZpiConnect.Domain.Enums;
namespace ZpiConnect.Domain.Entities.Projects;

/// <summary>
/// Klasa bazowa dla wszystkich materiałów projektowych: fiszki, plakatu i prezentacji.
/// </summary>
public abstract class ProjectMaterial
{
    /// <summary>Unikalny identyfikator materiału projektowego.</summary>
    public int Id { get; set; }
    /// <summary>Identyfikator projektu, do którego należy materiał.</summary>
    public int ProjectId { get; set; }
    /// <summary>Rodzaj materiału projektowego.</summary>
    public MaterialType MaterialType { get; set; }
    /// <summary>Data i godzina ostatniego przesłania lub zapisania materiału.</summary>
    public DateTimeOffset UploadedAt { get; set; }

    /// <summary>Projekt, którego dotyczy materiał.</summary>
    public Project Project { get; set; } = null!;
}
