using ZpiConnect.BusinessLogic.DTOs.Common;

namespace ZpiConnect.BusinessLogic.DTOs.Editions;

/// <summary>
/// Wynik operacji utworzenia lub aktualizacji edycji ZPI,
/// wraz z mapą błędów walidacji przypisanych do pól.
/// </summary>
public class ZpiEditionSaveResult
{
    /// <summary>
    /// Status operacji biznesowej
    /// </summary>
    public OperationStatus Status { get; private init; }

    /// <summary>
    /// Zapisana edycja ZPI w przypadku powodzenia operacji
    /// </summary>
    public ZpiEditionViewDto? Data { get; private init; }

    /// <summary>
    /// Klucz ogólnego komunikatu błędu (notFound / Forbidden)
    /// </summary>
    public string? ErrorKey { get; private init; }

    /// <summary>
    /// Mapa błędów walidacji przypisanych do nazw pól formularza
    /// FORMAT: klucz pola -> klucz komunikatu
    /// </summary>
    public IReadOnlyDictionary<string, string> FieldErrors { get; private init; } = new Dictionary<string, string>();

    /// <summary>
    /// Określa, czy operacja zakończyła się powodzeniem
    /// </summary>
    public bool IsSuccess => Status == OperationStatus.Success;

    private ZpiEditionSaveResult() {}

    /// <summary>
    /// Tworzy wynik powodzenia operacji zapisu
    /// </summary>
    /// <param name="data">Zapisana edycja ZPI</param>
    /// <returns></returns>
    public static ZpiEditionSaveResult Ok(ZpiEditionViewDto data) => new()
    {
        Status = OperationStatus.Success,
        Data = data
    };

    /// <summary>
    /// Tworzy wynik błędu walidacji z przypisaniem kluczy błędów do konkretnych pól.
    /// </summary>
    /// <param name="fieldErrors">Słownik błędów pól.</param>
    public static ZpiEditionSaveResult ValidationFailed(Dictionary<string, string> fieldErrors) => new()
    {
        Status = OperationStatus.ValidationFailed,
        FieldErrors = fieldErrors
    };

    /// <summary>
    /// Tworzy wynik oznaczający brak szukanej edycji
    /// </summary>
    /// <param name="errorKey">Klucz komunikatu błędu</param>
    /// <returns></returns>
    public static ZpiEditionSaveResult NotFound(string errorKey) => new()
    {
        Status = OperationStatus.NotFound,
        ErrorKey = errorKey
    };

    /// <summary>
    /// Tworzy wynik oznaczający brak możliwości edycji archiwalnej edycji ZPI
    /// </summary>
    /// <param name="errorKey">Klucz komunikatu błędu</param>
    /// <returns></returns>
    public static ZpiEditionSaveResult Forbidden(string errorKey) => new()
    {
        Status = OperationStatus.Forbidden,
        ErrorKey = errorKey
    };
}
