namespace ZpiConnect.Domain.Entities.Projects;

/// <summary>
/// Reprezentuje dopuszczalny format pliku dla materiałów projektowych.
/// </summary>
public class FileFormat
{
    /// <summary>Unikalny identyfikator formatu pliku.</summary>
    public int Id { get; set; }
    /// <summary>Rozszerzenie pliku, na przykład ".pdf" lub ".png".</summary>
    public required string Extension { get; set; }
    /// <summary>Maksymalny dopuszczalny rozmiar pliku w megabajtach.</summary>
    public double MaxSizeMb { get; set; }

    /// <summary>Pliki projektowe zapisane w tym formacie.</summary>
    public ICollection<ProjectFile> ProjectFiles { get; set; } = new List<ProjectFile>();
}
