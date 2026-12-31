namespace ZpiConnect.BusinessLogic.DTOs.Common;

/// <summary>
/// Podstawowe informacje o aktywnej edycji ZPI wyświetlane w nagłówku Pulpitu.
/// </summary>
public class ActiveEditionSummaryDto
{
    /// <summary>Rok akademicki aktywnej edycji, na przykład "2026/2027".</summary>
    public required string AcademicYear { get; init; }

    /// <summary>Termin graniczny przesyłania materiałów projektowych (UTC).</summary>
    public required DateTimeOffset? MaterialsDeadline { get; init; }

    /// <summary>Czy na kafelku harmonogramu należy wyświetlać linię "Następna prezentacja".</summary>
    public bool ShowNextPresentation { get; init; }

    /// <summary>Data i godzina rozpoczęcia najbliższego nadchodzącego pokazu (UTC) lub null.</summary>
    public DateTimeOffset? NextPresentationStartTime { get; init; }

    /// <summary>Sformatowana sala najbliższego pokazu lub null.</summary>
    public string? NextPresentationRoomDisplay { get; init; }
}
