using ZpiConnect.BusinessLogic.DTOs.Schedule;

namespace ZpiConnect.Web.Models.Schedule;

/// <summary>
/// Model modala wyboru edycji wyświetlanego harmonogramu.
/// </summary>
public class SelectEditionModalViewModel
{
    /// <summary>
    /// Identyfikator aktualnie wyświetlanej edycji ZPI.
    /// </summary>
    public int? SelectedEditionId { get; init; }

    /// <summary>
    /// Lista wszystkich edycji dostępnych do wyboru w polu rozwijanym.
    /// </summary>
    public IReadOnlyList<EditionOptionDto> AvailableEditions { get; init; } = [];
}
