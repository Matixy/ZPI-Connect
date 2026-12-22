namespace ZpiConnect.Domain.Entities.Projects;

/// <summary>
/// Reprezentuje plikowy materiał projektowy używany dla plakatu oraz jako baza prezentacji.
/// </summary>
public class ProjectFile : ProjectMaterial
{
    /// <summary>Identyfikator formatu pliku ze słownika.</summary>
    public int FileFormatId { get; set; }
    /// <summary>Rozmiar pliku w megabajtach.</summary>
    public double SizeMb { get; set; }
    /// <summary>Nazwa pliku widoczna dla użytkownika.</summary>
    public required string FileName { get; set; }
    /// <summary>Ścieżka do pliku zapisanego w magazynie aplikacji.</summary>
    public required string FilePath { get; set; }

    /// <summary>Format pliku odpowiadający jego rozszerzeniu.</summary>
    public FileFormat FileFormat { get; set; } = null!;
}
