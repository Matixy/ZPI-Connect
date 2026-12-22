namespace ZpiConnect.Domain.Entities.Events;

/// <summary>
/// Reprezentuje harmonogram wydarzenia ZPI-Day dla wybranej edycji ZPI.
/// </summary>
public class EventSchedule
{
    /// <summary>Unikalny identyfikator harmonogramu.</summary>
    public int Id { get; set; }
    /// <summary>Identyfikator edycji ZPI, której dotyczy harmonogram.</summary>
    public int EditionId { get; set; }
    /// <summary>Informacja, czy harmonogram został już opublikowany.</summary>
    public bool IsPublished { get; set; }
    /// <summary>Data i godzina publikacji harmonogramu.</summary>
    public DateTimeOffset? PublishedAt { get; set; }

    /// <summary>Powiązana edycja ZPI.</summary>
    public ZpiEdition Edition { get; set; } = null!;
    /// <summary>Lista terminów pokazów wchodzących w skład harmonogramu.</summary>
    public ICollection<PresentationSlot> PresentationSlots { get; set; } = new List<PresentationSlot>();
}
