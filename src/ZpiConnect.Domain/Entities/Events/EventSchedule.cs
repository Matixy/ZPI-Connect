namespace ZpiConnect.Domain.Entities.Events;

public class EventSchedule
{
    public int Id { get; set; }
    public int EditionId { get; set; }
    public bool IsPublished { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }

    public ZpiEdition Edition { get; set; } = null!;
    public ICollection<PresentationSlot> PresentationSlots { get; set; } = new List<PresentationSlot>();
}
