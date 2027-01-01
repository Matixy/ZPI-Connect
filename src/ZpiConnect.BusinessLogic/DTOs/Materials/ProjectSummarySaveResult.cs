using ZpiConnect.BusinessLogic.DTOs.Common;

namespace ZpiConnect.BusinessLogic.DTOs.Materials;

/// <summary>
/// Wynik operacji utworzenia lub aktualizacji fiszki projektowej wraz z mapą błędów walidacji pól.
/// </summary>
public class ProjectSummarySaveResult
{
    /// <summary>Status wyniku operacji zapisu.</summary>
    public OperationStatus Status { get; private init; }
    /// <summary>Data zapisania fiszki wyświetlana w komunikacie potwierdzenia (Snackbar).</summary>
    public DateTimeOffset? UploadedAt { get; private init; }
    /// <summary>Klucz ogólnego komunikatu błędu w zasobach lokalizacyjnych.</summary>
    public string? ErrorKey { get; private init; }
    /// <summary>Termin graniczny materiałów zwracany przy próbie zapisu po terminie.</summary>
    public DateTimeOffset? MaterialsDeadline { get; private init; }
    /// <summary>Mapa błędów walidacji przypisanych do nazw pól formularza (nazwa pola na klucz komunikatu).</summary>
    public IReadOnlyDictionary<string, string> FieldErrors { get; private init; } = new Dictionary<string, string>();

    /// <summary>Informacja, czy zapis fiszki zakończył się powodzeniem.</summary>
    public bool IsSuccess => Status == OperationStatus.Success;

    private ProjectSummarySaveResult() { }

    /// <summary>Tworzy wynik potwierdzający poprawne zapisanie fiszki.</summary>
    /// <param name="uploadedAt">Znacznik czasu zapisu fiszki w bazie.</param>
    public static ProjectSummarySaveResult Ok(DateTimeOffset uploadedAt)
    {
        return new ProjectSummarySaveResult { Status = OperationStatus.Success, UploadedAt = uploadedAt };
    }

    /// <summary>Tworzy wynik błędu walidacji z listą błędów dla konkretnych pól formularza.</summary>
    /// <param name="fieldErrors">Słownik błędów walidacji per pole.</param>
    public static ProjectSummarySaveResult ValidationFailed(Dictionary<string, string> fieldErrors)
    {
        return new ProjectSummarySaveResult { Status = OperationStatus.ValidationFailed, FieldErrors = fieldErrors };
    }

    /// <summary>Tworzy wynik blokady zapisu, gdy termin graniczny upłynął w trakcie edycji.</summary>
    /// <param name="materialsDeadline">Termin graniczny z edycji ZPI.</param>
    /// <param name="errorKey">Klucz komunikatu błędu.</param>
    public static ProjectSummarySaveResult DeadlineExceeded(DateTimeOffset materialsDeadline, string errorKey)
    {
        return new ProjectSummarySaveResult { Status = OperationStatus.DeadlineExceeded, MaterialsDeadline = materialsDeadline, ErrorKey = errorKey };
    }

    /// <summary>Tworzy wynik oznaczający brak szukanego projektu.</summary>
    /// <param name="errorKey">Klucz komunikatu błędu.</param>
    public static ProjectSummarySaveResult NotFound(string errorKey)
    {
        return new ProjectSummarySaveResult { Status = OperationStatus.NotFound, ErrorKey = errorKey };
    }

    /// <summary>Tworzy wynik oznaczający brak uprawnień do zapisu fiszki tego projektu.</summary>
    /// <param name="errorKey">Klucz komunikatu błędu.</param>
    public static ProjectSummarySaveResult Forbidden(string errorKey)
    {
        return new ProjectSummarySaveResult { Status = OperationStatus.Forbidden, ErrorKey = errorKey };
    }
}
