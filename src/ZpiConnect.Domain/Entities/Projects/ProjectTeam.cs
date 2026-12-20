using ZpiConnect.Domain.Entities.Events;
using ZpiConnect.Domain.Entities.Users;

namespace ZpiConnect.Domain.Entities.Projects;

public class ProjectTeam
{
    public int Id { get; set; }
    public int EditionId { get; set; }
    public int SupervisorId { get; set; }
    public required string Name { get; set; }

    public ZpiEdition Edition { get; set; } = null!;
    public UserRole Supervisor { get; set; } = null!;
    public ICollection<TeamMember> Members { get; set; } = new List<TeamMember>();
    public Project? Project { get; set; }
    public PresentationSlot? PresentationSlot { get; set; }
}
