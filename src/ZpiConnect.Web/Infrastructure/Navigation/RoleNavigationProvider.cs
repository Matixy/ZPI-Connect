using ZpiConnect.Domain.Enums;

namespace ZpiConnect.Web.Infrastructure.Navigation;

/// <summary>
/// źródło konfiguracji nawigacji bocznej oraz kart pulpitu w zależności od roli użytkownika.
/// </summary>
public static class RoleNavigationProvider
{
    /// <summary>
    /// Zwraca listę pozycji menu bocznego przypisanych do podanej roli.
    /// </summary>
    /// <param name="roleName">Nazwa roli użytkownika.</param>
    /// <returns>lista pozycji nawigacji.</returns>
    public static IReadOnlyList<NavigationItem> GetSidebarItems(string roleName) => roleName switch
    {
        RoleNames.ZPI_ORGANIZER =>
        [
            new("Nav_Dashboard", "home", "Home"),
            new("Nav_Editions", "layers", "Editions"),
            new("Nav_FileFormats", "description", "Errors", "NotFound", IsPlaceholder: true),
            new("Nav_Criteria", "checklist", "Errors", "NotFound", IsPlaceholder: true),
            new("Nav_Schedule", "calendar_today", "Schedule"),
            new("Nav_Report", "summarize", "Errors", "NotFound", IsPlaceholder: true),
            new("Nav_Gallery", "collections_bookmark", "Errors", "NotFound", IsPlaceholder: true)
        ],
        RoleNames.TEAM_MEMBER =>
        [
            new("Nav_Dashboard", "home", "Home"),
            new("Nav_Materials", "folder", "Materials"),
            new("Nav_Schedule", "calendar_today", "Schedule"),
            new("Nav_Grades", "grade", "Errors", "NotFound", IsPlaceholder: true),
            new("Nav_Chat", "chat", "Errors", "NotFound", IsPlaceholder: true),
            new("Nav_Gallery", "collections_bookmark", "Errors", "NotFound", IsPlaceholder: true)
        ],
        RoleNames.SUPERVISOR =>
        [
            // Brak pozycji Harmonogram dla Opiekuna (spójność z diagramem PU i [T-5]).
            new("Nav_Dashboard", "home", "Home"),
            new("Nav_Materials", "folder", "Materials"),
            new("Nav_Grades", "grade", "Errors", "NotFound", IsPlaceholder: true),
            new("Nav_Chat", "chat", "Errors", "NotFound", IsPlaceholder: true),
            new("Nav_Gallery", "collections_bookmark", "Errors", "NotFound", IsPlaceholder: true)
        ],
        RoleNames.COMMISSION_MEMBER =>
        [
            new("Nav_Dashboard", "home", "Home"),
            new("Nav_Materials", "folder", "Materials"),
            new("Nav_Schedule", "calendar_today", "Schedule"),
            new("Nav_PartialGrades", "fact_check", "Errors", "NotFound", IsPlaceholder: true),
            new("Nav_Criteria", "checklist", "Errors", "NotFound", IsPlaceholder: true),
            new("Nav_Gallery", "collections_bookmark", "Errors", "NotFound", IsPlaceholder: true)
        ],
        RoleNames.COMMISSION_CHAIR =>
        [
            new("Nav_Dashboard", "home", "Home"),
            new("Nav_Materials", "folder", "Materials"),
            new("Nav_Schedule", "calendar_today", "Schedule"),
            new("Nav_PartialGrades", "fact_check", "Errors", "NotFound", IsPlaceholder: true),
            new("Nav_Criteria", "checklist", "Errors", "NotFound", IsPlaceholder: true),
            new("Nav_FinalGrades", "workspace_premium", "Errors", "NotFound", IsPlaceholder: true),
            new("Nav_Gallery", "collections_bookmark", "Errors", "NotFound", IsPlaceholder: true)
        ],
        _ =>
        [
            new("Nav_Dashboard", "home", "Home")
        ]
    };

    /// <summary>
    /// Zwraca listę kart skrótów wyświetlanych na Pulpicie dla podanej roli.
    /// </summary>
    /// <param name="roleName">Nazwa roli użytkownika (stałe z RoleNames).</param>
    /// <returns>Uporządkowana lista kart Pulpitu (maksymalnie jedna z IsPrimary = true).</returns>
    public static IReadOnlyList<DashboardCardModel> GetDashboardCards(string roleName) => roleName switch
    {
        RoleNames.ZPI_ORGANIZER =>
        [
            new("Card_Editions_Title", "Card_Editions_Desc", "Card_Editions_Btn", "Editions", IsPrimary: true),
            new("Card_FileFormats_Title", "Card_FileFormats_Desc", "Card_FileFormats_Btn", "Errors", "NotFound"),
            new("Card_Criteria_Title", "Card_Criteria_Org_Desc", "Card_Criteria_Org_Btn", "Errors", "NotFound"),
            new("Card_Schedule_Title", "Card_Schedule_Org_Desc", "Card_Schedule_Org_Btn", "Schedule"),
            new("Card_Report_Title", "Card_Report_Desc", "Card_Report_Btn", "Errors", "NotFound")
        ],
        RoleNames.TEAM_MEMBER =>
        [
            new("Card_Materials_Title", "Card_Materials_Student_Desc", "Card_Materials_Btn", "Materials", IsPrimary: true),
            new("Card_Schedule_Title", "Card_Schedule_User_Desc", "Card_Schedule_Open_Btn", "Schedule"),
            new("Card_Grades_Title", "Card_Grades_Student_Desc", "Card_Grades_Btn", "Errors", "NotFound"),
            new("Card_Chat_Title", "Card_Chat_Student_Desc", "Card_Chat_Btn", "Errors", "NotFound")
        ],
        RoleNames.SUPERVISOR =>
        [
            new("Card_Materials_Title", "Card_Materials_Staff_Desc", "Card_Materials_Btn", "Materials", IsPrimary: true),
            new("Card_Grades_Title", "Card_Grades_Supervisor_Desc", "Card_Grades_Btn", "Errors", "NotFound"),
            new("Card_Chat_Title", "Card_Chat_Supervisor_Desc", "Card_Chat_Btn", "Errors", "NotFound")
        ],
        RoleNames.COMMISSION_MEMBER =>
        [
            new("Card_Materials_Title", "Card_Materials_Staff_Desc", "Card_Materials_Btn", "Materials", IsPrimary: true),
            new("Card_Schedule_Title", "Card_Schedule_User_Desc", "Card_Schedule_Open_Btn", "Schedule"),
            new("Card_PartialGrades_Title", "Card_PartialGrades_Desc", "Card_PartialGrades_Btn", "Errors", "NotFound"),
            new("Card_Criteria_Title", "Card_Criteria_Jury_Desc", "Card_Criteria_Jury_Btn", "Errors", "NotFound")
        ],
        RoleNames.COMMISSION_CHAIR =>
        [
            new("Card_Materials_Title", "Card_Materials_Staff_Desc", "Card_Materials_Btn", "Materials", IsPrimary: true),
            new("Card_Schedule_Title", "Card_Schedule_User_Desc", "Card_Schedule_Open_Btn", "Schedule"),
            new("Card_PartialGrades_Title", "Card_PartialGrades_Desc", "Card_PartialGrades_Btn", "Errors", "NotFound"),
            new("Card_Criteria_Title", "Card_Criteria_Jury_Desc", "Card_Criteria_Jury_Btn", "Errors", "NotFound"),
            new("Card_FinalGrades_Title", "Card_FinalGrades_Desc", "Card_FinalGrades_Btn", "Errors", "NotFound")
        ],
        _ => []
    };
}
