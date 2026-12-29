using ZpiConnect.BusinessLogic.DTOs.Common;

namespace ZpiConnect.BusinessLogic.Services.Interfaces;

/// <summary>
/// Interfejs serwisu dostarczającego dane kontekstowe dla wspólnego Pulpitu.
/// </summary>
public interface IDashboardService
{
    /// <summary>
    /// Pobiera skrócone informacje o aktualnie aktywnej edycji ZPI.
    /// </summary>
    /// <returns>Podsumowanie aktywnej edycji lub null, jeśli w bazie nie ma żadnej edycji.</returns>
    Task<ActiveEditionSummaryDto?> GetActiveEditionSummaryAsync();
}
