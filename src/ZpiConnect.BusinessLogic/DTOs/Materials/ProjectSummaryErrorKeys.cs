namespace ZpiConnect.BusinessLogic.DTOs.Materials;

/// <summary>
/// Stałe z kluczami komunikatów błędów dla przypadku użycia tworzenia i edycji fiszki projektowej.
/// </summary>
public static class ProjectSummaryErrorKeys
{
    /// <summary>Brak uprawnień do tworzenia lub edycji fiszki tego projektu.</summary>
    public const string FORBIDDEN = "Summary_Error_Forbidden";
    /// <summary>Nie znaleziono wskazanego projektu.</summary>
    public const string PROJECT_NOT_FOUND = "Summary_Error_ProjectNotFound";
    /// <summary>Upłynął termin graniczny na przesyłanie i edycję materiałów projektowych.</summary>
    public const string DEADLINE_EXCEEDED = "Summary_Error_DeadlineExceeded";
    /// <summary>Pole założeń w wersji polskiej jest wymagane.</summary>
    public const string ASSUMPTIONS_PL_REQUIRED = "Summary_Error_AssumptionsPlRequired";
    /// <summary>Pole założeń w wersji angielskiej jest wymagane.</summary>
    public const string ASSUMPTIONS_EN_REQUIRED = "Summary_Error_AssumptionsEnRequired";
    /// <summary>Pole celów w wersji polskiej jest wymagane.</summary>
    public const string OBJECTIVES_PL_REQUIRED = "Summary_Error_ObjectivesPlRequired";
    /// <summary>Pole celów w wersji angielskiej jest wymagane.</summary>
    public const string OBJECTIVES_EN_REQUIRED = "Summary_Error_ObjectivesEnRequired";
    /// <summary>Pole rezultatów w wersji polskiej jest wymagane.</summary>
    public const string RESULTS_PL_REQUIRED = "Summary_Error_ResultsPlRequired";
    /// <summary>Pole rezultatów w wersji angielskiej jest wymagane.</summary>
    public const string RESULTS_EN_REQUIRED = "Summary_Error_ResultsEnRequired";
    /// <summary>Wymagane jest przypisanie co najmniej jednej technologii do fiszki.</summary>
    public const string TECHNOLOGIES_REQUIRED = "Summary_Error_TechnologiesRequired";
    /// <summary>Nazwa technologii przekracza maksymalną dopuszczalną długość 100 znaków.</summary>
    public const string TECHNOLOGY_TOO_LONG = "Summary_Error_TechnologyTooLong";
}
