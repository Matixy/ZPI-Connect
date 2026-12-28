using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.DTOs.Materials;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.BusinessLogic.Services.Strategies;

/// <summary>
/// Interfejs wzorca projektowego Strategia odpowiadający za przygotowanie konkretnego typu materiału do pobrania.
/// </summary>
public interface IMaterialDownloadStrategy
{
    /// <summary>
    /// Sprawdza, czy dana strategia obsługuje wskazany rodzaj materiału projektowego.
    /// </summary>
    /// <param name="materialType">Rodzaj materiału projektowego.</param>
    /// <returns>Wartość true, jeśli strategia potrafi przygotować ten rodzaj materiału.</returns>
    bool CanHandle(MaterialType materialType);

    /// <summary>
    /// Przygotowuje zawartość binarną materiału projektowego do podglądu lub pobrania.
    /// </summary>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <param name="materialType">Rodzaj materiału projektowego.</param>
    /// <param name="contentRootPath">Ścieżka katalogu głównego aplikacji webowej służąca do odczytu plików.</param>
    /// <returns>Zawartość binarna pliku wraz z typem i nazwą lub status błędu.</returns>
    Task<OperationResult<FileContentDto>> PrepareDownloadAsync(int projectId, MaterialType materialType, string contentRootPath);
}
