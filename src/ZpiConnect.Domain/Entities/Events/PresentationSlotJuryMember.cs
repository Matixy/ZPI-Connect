using ZpiConnect.Domain.Entities.Users;

namespace ZpiConnect.Domain.Entities.Events;

/// <summary>
/// Reprezentuje przypisanie członka komisji do oceny konkretnego terminu pokazu.
/// </summary>
public class PresentationSlotJuryMember
{
    /// <summary>Identyfikator terminu pokazu.</summary>
    public int SlotId { get; set; }
    /// <summary>Identyfikator przypisania roli członka komisji.</summary>
    public int CommissionMemberId { get; set; }

    /// <summary>Termin pokazu, którego dotyczy przypisanie.</summary>
    public PresentationSlot Slot { get; set; } = null!;
    /// <summary>Członek komisji przypisany do tego pokazu.</summary>
    public UserRole CommissionMember { get; set; } = null!;
}
