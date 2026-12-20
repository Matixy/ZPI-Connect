using ZpiConnect.Domain.Entities.Users;

namespace ZpiConnect.Domain.Entities.Events;

public class PresentationSlotJuryMember
{
    public int SlotId { get; set; }
    public int CommissionMemberId { get; set; }

    public PresentationSlot Slot { get; set; } = null!;
    public UserRole CommissionMember { get; set; } = null!;
}
