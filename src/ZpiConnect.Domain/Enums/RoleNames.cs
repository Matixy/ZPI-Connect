namespace ZpiConnect.Domain.Enums;

/// <summary>
/// Stałe zawierające nazwy ról przechowywanych w tabeli roles.
/// </summary>
public static class RoleNames
{
    /// <summary>Rola organizatora kursu ZPI.</summary>
    public const string ZPI_ORGANIZER = "ZpiOrganizer";
    /// <summary>Rola opiekuna zespołu projektowego.</summary>
    public const string SUPERVISOR = "Supervisor";
    /// <summary>Rola członka komisji oceniającej.</summary>
    public const string COMMISSION_MEMBER = "CommissionMember";
    /// <summary>Rola przewodniczącego komisji oceniającej.</summary>
    public const string COMMISSION_CHAIR = "CommissionChair";
    /// <summary>Rola studenta będącego członkiem zespołu projektowego.</summary>
    public const string TEAM_MEMBER = "TeamMember";
    /// <summary>Rola koordynatora zapisów ZPI.</summary>
    public const string ENROLLMENT_COORDINATOR = "EnrollmentCoordinator";
}
