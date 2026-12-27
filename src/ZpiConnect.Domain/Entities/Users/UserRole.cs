using ZpiConnect.Domain.Entities.Events;
using ZpiConnect.Domain.Entities.Projects;
namespace ZpiConnect.Domain.Entities.Users;

/// <summary>
/// Reprezentuje przypisanie konkretnej roli do użytkownika systemu.
/// </summary>
public class UserRole
{
    /// <summary>Unikalny identyfikator przypisania roli.</summary>
    public int Id { get; set; }
    /// <summary>Identyfikator użytkownika.</summary>
    public required int UserId { get; set; }
    /// <summary>Identyfikator roli.</summary>
    public required int RoleId { get; set; }

    /// <summary>Przypisana rola.</summary>
    public Role Role { get; set; } = null!;
    /// <summary>Użytkownik posiadający tę rolę.</summary>
    public User User { get; set; } = null!;

    /// <summary>Dane członka zespołu, jeśli ta rola dotyczy studenta w zespole.</summary>
    public TeamMember? TeamMember { get; set; }
    /// <summary>Zespoły projektowe nadzorowane przez użytkownika w roli opiekuna.</summary>
    public ICollection<ProjectTeam> SupervisedTeams { get; set; } = new List<ProjectTeam>();
    /// <summary>Terminy pokazów przypisane użytkownikowi jako członkowi komisji.</summary>
    public ICollection<PresentationSlotJuryMember> AssignedPresentationSlots { get; set; } = new List<PresentationSlotJuryMember>();
}
