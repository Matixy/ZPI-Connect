namespace ZpiConnect.BusinessLogic.DTOs.Editions;

/// <summary>
/// Stałe klucze komunikatów błędów dla operacji na edycjach ZPI (tłumaczone w warstwie Web przez zasoby w localize)
/// </summary>
public static class EditionErrorKeys
{
    /// <summary>Pole roku akademickiego jest puste.</summary>
    public const string ACADEMIC_YEAR_REQUIRED = "Editions_Err_AcademicYearRequired";
    /// <summary>Wartość roku akademickiego przekracza maksymalną długość kolumny (32 znaki).</summary>
    public const string ACADEMIC_YEAR_TOO_LONG = "Editions_Err_AcademicYearTooLong";
    /// <summary>Edycja o podanym roku akademickim już istnieje.</summary>
    public const string ACADEMIC_YEAR_DUPLICATE = "Editions_Err_AcademicYearDuplicate";
    /// <summary>Rok akademicki nie ma poprawnego formatu RRRR/(RRRR+1), np. 2026/2027.</summary>
    public const string ACADEMIC_YEAR_INVALID_FORMAT = "Editions_Err_AcademicYearInvalidFormat";
    /// <summary>Pole terminu granicznego materiałów jest puste.</summary>
    public const string MATERIALS_DEADLINE_REQUIRED = "Editions_Err_MaterialsDeadlineRequired";
    /// <summary>Pole terminu granicznego ocen jest puste.</summary>
    public const string GRADES_DEADLINE_REQUIRED = "Editions_Err_GradesDeadlineRequired";
    /// <summary>Wprowadzona data i godzina ma nieprawidłowy format lub nie istnieje (np. zmiana czasu).</summary>
    public const string INVALID_DATE_FORMAT = "Editions_Err_InvalidDateFormat";
    /// <summary>Termin graniczny ocen nie jest późniejszy niż termin graniczny materiałów.</summary>
    public const string GRADES_MUST_BE_AFTER_MATERIALS = "Editions_Err_GradesMustBeAfterMaterials";
    /// <summary>Edycja o podanym identyfikatorze nie istnieje.</summary>
    public const string NOT_FOUND = "Editions_Err_NotFound";
    /// <summary>Próba edycji archiwalnej edycji ZPI (tylko do odczytu).</summary>
    public const string ARCHIVED_READ_ONLY = "Editions_Err_ArchivedReadOnly";
}
