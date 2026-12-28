namespace ZpiConnect.BusinessLogic.DTOs.Common;

/// <summary>
/// Uniwersalny wynik operacji biznesowej zawierający status, opcjonalne dane oraz komunikat błędu.
/// </summary>
/// <typeparam name="T">Typ zwracanych danych w przypadku powodzenia operacji.</typeparam>
public class OperationResult<T>
{
    /// <summary>Status zakończenia operacji.</summary>
    public OperationStatus Status { get; private set; }
    /// <summary>Dane wynikowe dostępne, gdy operacja zakończyła się powodzeniem.</summary>
    public T? Data { get; private set; }
    /// <summary>Opcjonalny komunikat opisujący przyczynę niepowodzenia.</summary>
    public string? ErrorMessage { get; private set; }

    /// <summary>Informacja, czy operacja zakończyła się sukcesem.</summary>
    public bool IsSuccess => Status == OperationStatus.Success;

    private OperationResult() { }

    /// <summary>
    /// Tworzy wynik oznaczający powodzenie operacji z przekazanymi danymi.
    /// </summary>
    /// <param name="data">Dane zwrócone przez operację.</param>
    /// <returns>Wynik operacji ze statusem Success.</returns>
    public static OperationResult<T> Ok(T data)
    {
        return new OperationResult<T> { Status = OperationStatus.Success, Data = data };
    }

    /// <summary>
    /// Tworzy wynik oznaczający brak szukanego zasobu.
    /// </summary>
    /// <param name="errorMessage">Opcjonalny komunikat błędu.</param>
    /// <returns>Wynik operacji ze statusem NotFound.</returns>
    public static OperationResult<T> NotFound(string? errorMessage = null)
    {
        return new OperationResult<T> { Status = OperationStatus.NotFound, ErrorMessage = errorMessage };
    }

    /// <summary>
    /// Tworzy wynik oznaczający brak uprawnień użytkownika do zasobu lub akcji.
    /// </summary>
    /// <param name="errorMessage">Opcjonalny komunikat błędu.</param>
    /// <returns>Wynik operacji ze statusem Forbidden.</returns>
    public static OperationResult<T> Forbidden(string? errorMessage = null)
    {
        return new OperationResult<T> { Status = OperationStatus.Forbidden, ErrorMessage = errorMessage };
    }

    /// <summary>
    /// Tworzy wynik oznaczający błąd walidacji danych wejściowych.
    /// </summary>
    /// <param name="errorMessage">Opcjonalny komunikat błędu.</param>
    /// <returns>Wynik operacji ze statusem ValidationFailed.</returns>
    public static OperationResult<T> ValidationFailed(string? errorMessage = null)
    {
        return new OperationResult<T> { Status = OperationStatus.ValidationFailed, ErrorMessage = errorMessage };
    }
}
