using ZpiConnect.Domain.Entities.Projects;

namespace ZpiConnect.Domain.Entities.Events;

public class PresentationSlot
{
    public int Id { get; set; }
    public int ScheduleId { get; set; }
    public int RoomId { get; set; }
    public int? TeamId { get; set; }
    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset EndTime { get; set; }

    public EventSchedule Schedule { get; set; } = null!;
    public PresentationRoom Room { get; set; } = null!;
    public ProjectTeam? Team { get; set; }
    public ICollection<PresentationSlotJuryMember> JuryMembers { get; set; } = new List<PresentationSlotJuryMember>();
}
