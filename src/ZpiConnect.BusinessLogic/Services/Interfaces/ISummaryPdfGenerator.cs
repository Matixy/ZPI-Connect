using ZpiConnect.BusinessLogic.DTOs.Materials;
namespace ZpiConnect.BusinessLogic.Services.Interfaces;

/// <summary>
/// Interfejs generatora dokumentu PDF na podstawie danych dwujęzycznej fiszki projektowej.
/// </summary>
public interface ISummaryPdfGenerator
{
    /// <summary>
    /// Generuje plik PDF zawierający założenia, cele, rezultaty w wersji polskiej i angielskiej oraz listę technologii.
    /// </summary>
    /// <param name="summary">Dane fiszki projektowej do umieszczenia w dokumencie.</param>
    /// <returns>Tablica bajtów wygenerowanego pliku PDF.</returns>
    byte[] Generate(ProjectSummaryViewDto summary);
}