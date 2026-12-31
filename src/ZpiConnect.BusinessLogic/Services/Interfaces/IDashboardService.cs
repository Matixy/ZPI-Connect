using ZpiConnect.BusinessLogic.DTOs.Common;

namespace ZpiConnect.BusinessLogic.Services.Interfaces;

/// <summary>
/// Interfejs serwisu dostarczającego dane kontekstowe dla wspólnego Pulpitu.
/// </summary>
public interface IDashboardService
{
    /// <summary>
    /// Pobiera informacje o aktywnej edycji ZPI oraz — dla studentów i komisji — najbliższym terminie pokazu.
    /// </summary>
    /// <param name="user">Kontekst zalogowanego użytkownika.</param>
    /// <returns>Podsumowanie kontekstowe dla Pulpitu.</returns>
    Task<ActiveEditionSummaryDto> GetDashboardSummaryAsync(UserContextDto user);
}
