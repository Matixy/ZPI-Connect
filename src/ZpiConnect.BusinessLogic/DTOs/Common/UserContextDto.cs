using ZpiConnect.Domain.Enums;

namespace ZpiConnect.BusinessLogic.DTOs.Common;

/// <summary>
/// Kontekst aktualnie zalogowanego użytkownika przekazywany z warstwy prezentacji do serwisów.
/// </summary>
public class UserContextDto
{
    /// <summary>Identyfikator zalogowanego użytkownika.</summary>
    public required int UserId { get; init; }
    /// <summary>Kolekcja nazw ról przypisanych do zalogowanego użytkownika.</summary>
    public IReadOnlyCollection<string> Roles { get; init; } = new List<string>();

    /// <summary>Określa, czy użytkownik pełni rolę członka zespołu projektowego.</summary>
    public bool IsTeamMember => Roles.Contains(RoleNames.TEAM_MEMBER);
    /// <summary>Określa, czy użytkownik pełni rolę opiekuna zespołów.</summary>
    public bool IsSupervisor => Roles.Contains(RoleNames.SUPERVISOR);
    /// <summary>Określa, czy użytkownik jest członkiem lub przewodniczącym komisji oceniającej.</summary>
    public bool IsCommissionMemberOrChair =>
        Roles.Contains(RoleNames.COMMISSION_MEMBER) || Roles.Contains(RoleNames.COMMISSION_CHAIR);
    /// <summary>Określa, czy użytkownik ma uprawnienia do przeglądania materiałów projektowych.</summary>
    public bool CanAccessMaterials => IsTeamMember || IsSupervisor || IsCommissionMemberOrChair;
}
