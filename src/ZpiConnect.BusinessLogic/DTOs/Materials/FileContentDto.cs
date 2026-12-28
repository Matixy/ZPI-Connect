namespace ZpiConnect.BusinessLogic.DTOs.Materials;

/// <summary>
/// Obiekt przenoszący zawartość binarną pliku, typ oraz nazwę pliku do podglądu lub pobrania.
/// </summary>
public class FileContentDto
{
    /// <summary>Surowe bajty pliku lub wygenerowanego dokumentu PDF.</summary>
    public required byte[] Content { get; set; }
    /// <summary>Typ określający format zawartości, na przykład "application/pdf".</summary>
    public required string ContentType { get; set; }
    /// <summary>Nazwa pliku sugerowana podczas pobierania przez przeglądarkę.</summary>
    public required string FileName { get; set; }
}