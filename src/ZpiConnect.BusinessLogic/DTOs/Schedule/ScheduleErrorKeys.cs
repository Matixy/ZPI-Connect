namespace ZpiConnect.BusinessLogic.DTOs.Schedule;

/// <summary>
/// Stałe klucze komunikatów błędów dla przypadku użycia R odczyt harmonogramu.
/// </summary>
public static class ScheduleErrorKeys
{
    /// <summary>
    /// Użytkownik nie ma uprawnień do odczytu harmonogramu.
    /// </summary>
    public const string ACCESS_DENIED = "Schedule_Err_AccessDenied";

    /// <summary>
    /// Wybrana edycja ZPI nie istnieje w systemie.
    /// </summary>
    public const string EDITION_NOT_FOUND = "Schedule_Err_EditionNotFound";
}
