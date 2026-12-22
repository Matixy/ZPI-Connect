namespace ZpiConnect.Domain.Entities.Events;

/// <summary>
/// Reprezentuje salę uczelnianą, w której odbywają się pokazy projektów.
/// </summary>
public class PresentationRoom
{
    /// <summary>Unikalny identyfikator sali.</summary>
    public int Id { get; set; }
    /// <summary>Oznaczenie budynku, na przykład "C-13".</summary>
    public required string Building { get; set; }
    /// <summary>Numer sali w budynku, na przykład "S. 1.25".</summary>
    public required string RoomNumber { get; set; }

    /// <summary>Terminy pokazów zaplanowane w tej sali.</summary>
    public ICollection<PresentationSlot> PresentationSlots { get; set; } = new List<PresentationSlot>();
}
