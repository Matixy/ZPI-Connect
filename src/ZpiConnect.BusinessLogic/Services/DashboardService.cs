using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.Services.Interfaces;
using ZpiConnect.DataAccess.Repositories.Interfaces;

namespace ZpiConnect.BusinessLogic.Services;

/// <summary>
/// Implementacja serwisu Pulpitu korzystająca z repozytorium edycji ZPI.
/// </summary>
public class DashboardService : IDashboardService
{
    private readonly IZpiEditionRepository _editionRepository;

    /// <summary>
    /// Tworzy instancję serwisu Pulpitu.
    /// </summary>
    /// <param name="editionRepository">Repozytorium edycji ZPI.</param>
    public DashboardService(IZpiEditionRepository editionRepository)
    {
        _editionRepository = editionRepository;
    }

    /// <inheritdoc />
    public async Task<ActiveEditionSummaryDto?> GetActiveEditionSummaryAsync()
    {
        var activeEdition = await _editionRepository.GetActiveEditionAsync();
        if (activeEdition is null)
        {
            return null;
        }

        return new ActiveEditionSummaryDto
        {
            AcademicYear = activeEdition.AcademicYear,
            MaterialsDeadline = activeEdition.MaterialsDeadline
        };
    }
}
