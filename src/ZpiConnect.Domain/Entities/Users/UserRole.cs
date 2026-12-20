using ZpiConnect.Domain.Entities.Events;
using ZpiConnect.Domain.Entities.Projects;
namespace ZpiConnect.Domain.Entities.Users;

public class UserRole
{
    public int Id { get; set; }
    public required int UserId { get; set; }
    public required int RoleId { get; set; }

    public Role Role { get; set; } = null!;
    public User User { get; set; } = null!;

    public TeamMember? TeamMember { get; set; }
    public ICollection<ProjectTeam> SupervisedTeams { get; set; } = new List<ProjectTeam>();
    public ICollection<PresentationSlotJuryMember> AssignedPresentationSlots { get; set; } = new List<PresentationSlotJuryMember>();
}