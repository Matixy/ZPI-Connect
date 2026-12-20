namespace ZpiConnect.Domain.Entities.Events;

public class PresentationRoom
{
    public int Id { get; set; }
    public required string Building { get; set; }
    public required string RoomNumber { get; set; }

    public ICollection<PresentationSlot> PresentationSlots { get; set; } = new List<PresentationSlot>();
}
