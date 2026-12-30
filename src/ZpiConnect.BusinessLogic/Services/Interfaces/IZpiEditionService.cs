using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.DTOs.Editions;

namespace ZpiConnect.BusinessLogic.Services.Interfaces;

/// <summary>
/// Interfejs serwisu obsługującego przypadek użycia CRU edycja ZPI
/// </summary>
public interface IZpiEditionService
{
    /// <summary>
    /// Pobiera listę wszystkich edycji ZPI posortowanych malejąco według roku akademickiego
    /// </summary>
    /// <returns>Lista edycji z flagą IsEditable określającą możliwość edycji.</returns>
    Task<List<ZpiEditionViewDto>> GetAllEditionsAsync();

    /// <summary>
    /// Pobiera edycję ZPI do otwarcia w formularzu edycji,
    /// weryfikując jej istnienie oraz status archiwalny
    /// </summary>
    /// <param name="id">Identyfikator edycji ZPI.</param>
    /// <returns>Wynik operacji z danymi edycji lub błędem (NotFound / Forbidden).</returns>
    Task<OperationResult<ZpiEditionViewDto>> GetEditionForEditAsync(int id);

    /// <summary>
    /// Waliduje i tworzy nową edycję ZPI.
    /// </summary>
    /// <param name="dto">Dane nowej edycji z formularza.</param>
    /// <returns>Wynik zapisu zawierający zapisaną edycję lub błędy przypisane do pól.</returns>
    Task<ZpiEditionSaveResult> CreateEditionAsync(ZpiEditionCreateDto dto);

    /// <summary>
    /// Waliduje i aktualizuje terminy graniczne istniejącej, niearchiwalnej edycji ZPI.
    /// </summary>
    /// <param name="dto">Nowe terminy graniczne dla edycji.</param>
    /// <returns>Wynik zapisu zawierający zaktualizowaną edycję lub błędy przypisane do pól.</returns>
    Task<ZpiEditionSaveResult> UpdateEditionAsync(ZpiEditionUpdateDto dto);
}
