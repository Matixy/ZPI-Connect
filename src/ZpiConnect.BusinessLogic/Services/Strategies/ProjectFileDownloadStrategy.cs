using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.DTOs.Materials;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.BusinessLogic.Services.Strategies;

/// <summary>
/// Strategia przygotowania do podglądu lub pobrania materiałów plikowych (plakatu oraz prezentacji multimedialnej).
/// </summary>
public class ProjectFileDownloadStrategy : IMaterialDownloadStrategy
{
    private readonly IProjectRepository _projectRepository;

    /// <summary>
    /// Tworzy instancję strategii z wstrzykniętym repozytorium projektów.
    /// </summary>
    /// <param name="projectRepository">Repozytorium umożliwiające odczyt metadanych pliku z bazy danych.</param>
    public ProjectFileDownloadStrategy(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    /// <summary>
    /// Określa, że ta strategia obsługuje plakat projektowy oraz prezentację multimedialną.
    /// </summary>
    /// <param name="materialType">Rodzaj materiału projektowego.</param>
    /// <returns>Wartość true dla plakatu i prezentacji, w przeciwnym razie false.</returns>
    public bool CanHandle(MaterialType materialType)
    {
        return materialType == MaterialType.ProjectPoster || materialType == MaterialType.MultimediaPresentation;
    }

    /// <summary>
    /// Odczytuje metadane pliku z bazy, weryfikuje bezpieczeństwo ścieżki i wczytuje zawartość pliku z dysku.
    /// </summary>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <param name="materialType">Rodzaj materiału (plakat lub prezentacja).</param>
    /// <param name="contentRootPath">Ścieżka katalogu głównego aplikacji webowej.</param>
    /// <returns>Zawartość pliku wraz z typem MIME i nazwą lub status NotFound.</returns>
    public async Task<OperationResult<FileContentDto>> PrepareDownloadAsync(int projectId, MaterialType materialType, string contentRootPath)
    {
        var projectFile = await _projectRepository.GetFileMaterialAsync(projectId, materialType);
        if (projectFile is null)
        {
            return OperationResult<FileContentDto>.NotFound("Not found project file");
        }

        var rootFullPath = Path.GetFullPath(contentRootPath);
        if (!rootFullPath.EndsWith(Path.DirectorySeparatorChar))
        {
            rootFullPath += Path.DirectorySeparatorChar;
        }

        var fileFullPath = Path.GetFullPath(Path.Combine(rootFullPath, projectFile.FilePath));
        if (!fileFullPath.StartsWith(rootFullPath, StringComparison.OrdinalIgnoreCase) || !File.Exists(fileFullPath))
        {
            return OperationResult<FileContentDto>.NotFound("File doesn't exist");
        }

        var content = await File.ReadAllBytesAsync(fileFullPath);
        var extension = projectFile.FileFormat?.Extension ?? Path.GetExtension(projectFile.FileName);
        var contentType = ResolveContentType(extension);

        return OperationResult<FileContentDto>.Ok(new FileContentDto
        {
            Content = content,
            ContentType = contentType,
            FileName = projectFile.FileName
        });
    }

    /// <summary>
    /// Dopasowuje typ MIME na podstawie rozszerzenia pliku.
    /// </summary>
    /// <param name="extension">Rozszerzenie pliku, na przykład ".pdf" lub ".png".</param>
    /// <returns>Odpowiedni typ MIME dla przeglądarki.</returns>
    private static string ResolveContentType(string extension)
    {
        var ext = extension.ToLowerInvariant();
        switch (ext)
        {
            case ".pdf":
                return "application/pdf";

            case ".png":
                return "image/png";

            case ".jpg":
            case ".jpeg":
                return "image/jpeg";

            default:
                return "application/octet-stream";
        }
    }
}