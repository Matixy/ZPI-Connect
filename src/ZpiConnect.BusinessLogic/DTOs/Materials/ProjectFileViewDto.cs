using ZpiConnect.Domain.Enums;

namespace ZpiConnect.BusinessLogic.DTOs.Materials;

/// <summary>
/// Model danych dla ekranu podglądu plakatu projektowego lub prezentacji multimedialnej.
/// </summary>
public class ProjectFileViewDto
{
    /// <summary>Identyfikator projektu.</summary>
    public int ProjectId { get; set; }
    /// <summary>Temat projektu.</summary>
    public required string ProjectTopic { get; set; }
    /// <summary>Rodzaj wyświetlanego materiału (plakat lub prezentacja).</summary>
    public MaterialType MaterialType { get; set; }
    /// <summary>Nazwa pliku widoczna w nagłówku podglądu.</summary>
    public required string FileName { get; set; }
    /// <summary>Rozmiar pliku w megabajtach.</summary>
    public double SizeMb { get; set; }
    /// <summary>Data i godzina przesłania pliku.</summary>
    public DateTimeOffset UploadedAt { get; set; }
    /// <summary>Rozszerzenie pliku, na przykład ".pdf" lub ".png".</summary>
    public required string Extension { get; set; }
    /// <summary>Status zgody na publikację (uzupełniany wyłącznie dla prezentacji multimedialnej).</summary>
    public bool? ShareConsent { get; set; }
}