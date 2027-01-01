namespace ZpiConnect.BusinessLogic.DTOs.Common;

/// <summary>
/// Status wyniku operacji wykonanej w warstwie logiki biznesowej.
/// </summary>
public enum OperationStatus
{
    /// <summary>Operacja zakończyła się powodzeniem.</summary>
    Success,
    /// <summary>Nie znaleziono żądanego zasobu w systemie.</summary>
    NotFound,
    /// <summary>Użytkownik nie ma uprawnień do wykonania tej operacji.</summary>
    Forbidden,
    /// <summary>Przesłane dane nie przeszły walidacji.</summary>
    ValidationFailed,
    /// <summary>Przekroczono termin graniczny.</summary>
    DeadlineExceeded
}
