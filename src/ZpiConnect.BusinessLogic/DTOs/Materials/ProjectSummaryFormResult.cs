using ZpiConnect.BusinessLogic.DTOs.Common;

namespace ZpiConnect.BusinessLogic.DTOs.Materials;

/// <summary>
/// Wynik próby otwarcia formularza fiszki projektowej z uwzględnieniem weryfikacji terminu granicznego.
/// </summary>
public class ProjectSummaryFormResult
{
    /// <summary>Status wyniku operacji.</summary>
    public OperationStatus Status { get; private init; }
    /// <summary>Dane do wyświetlenia w formularzu (wypełnione wyłącznie przy powodzeniu).</summary>
    public ProjectSummaryEditDto? Data { get; private init; }
    /// <summary>Klucz komunikatu błędu w zasobach lokalizacyjnych.</summary>
    public string? ErrorKey { get; private init; }
    /// <summary>Termin graniczny materiałów przekazywany do komunikatu modalnego po upływie terminu.</summary>
    public DateTimeOffset? MaterialsDeadline { get; private init; }

    /// <summary>Informacja, czy można otworzyć formularz edycji fiszki.</summary>
    public bool IsSuccess => Status == OperationStatus.Success;

    private ProjectSummaryFormResult() { }

    /// <summary>Tworzy wynik zezwalający na otwarcie formularza fiszki.</summary>
    /// <param name="data">Dane przygotowane dla formularza.</param>
    public static ProjectSummaryFormResult Ok(ProjectSummaryEditDto data)
    {
        return new ProjectSummaryFormResult { Status = OperationStatus.Success, Data = data };
    }

    /// <summary>Tworzy wynik blokady formularza z powodu przekroczenia terminu granicznego.</summary>
    /// <param name="materialsDeadline">Termin graniczny z edycji ZPI.</param>
    /// <param name="errorKey">Klucz komunikatu błędu.</param>
    public static ProjectSummaryFormResult DeadlineExceeded(DateTimeOffset materialsDeadline, string errorKey)
    {
        return new ProjectSummaryFormResult { Status = OperationStatus.DeadlineExceeded, MaterialsDeadline = materialsDeadline, ErrorKey = errorKey };
    }

    /// <summary>Tworzy wynik oznaczający brak szukanego projektu.</summary>
    /// <param name="errorKey">Klucz komunikatu błędu.</param>
    public static ProjectSummaryFormResult NotFound(string errorKey)
    {
        return new ProjectSummaryFormResult { Status = OperationStatus.NotFound, ErrorKey = errorKey };
    }

    /// <summary>Tworzy wynik oznaczający brak uprawnień do edycji fiszki tego projektu.</summary>
    /// <param name="errorKey">Klucz komunikatu błędu.</param>
    public static ProjectSummaryFormResult Forbidden(string errorKey)
    {
        return new ProjectSummaryFormResult { Status = OperationStatus.Forbidden, ErrorKey = errorKey };
    }
}
