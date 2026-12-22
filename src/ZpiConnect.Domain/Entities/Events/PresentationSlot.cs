using ZpiConnect.Domain.Entities.Projects;

namespace ZpiConnect.Domain.Entities.Events;

/// <summary>
/// Reprezentuje pojedynczy termin pokazu projektu w harmonogramie ZPI-Day.
/// </summary>
public class PresentationSlot
{
    /// <summary>Unikalny identyfikator terminu pokazu.</summary>
    public int Id { get; set; }
    /// <summary>Identyfikator harmonogramu, do którego należy termin.</summary>
    public int ScheduleId { get; set; }
    /// <summary>Identyfikator sali prezentacyjnej.</summary>
    public int RoomId { get; set; }
    /// <summary>Opcjonalny identyfikator zespołu przypisanego do tego terminu.</summary>
    public int? TeamId { get; set; }
    /// <summary>Data i godzina rozpoczęcia pokazu.</summary>
    public DateTimeOffset StartTime { get; set; }
    /// <summary>Data i godzina zakończenia pokazu.</summary>
    public DateTimeOffset EndTime { get; set; }

    /// <summary>Harmonogram wydarzenia zawierający ten termin.</summary>
    public EventSchedule Schedule { get; set; } = null!;
    /// <summary>Sala, w której odbywa się pokaz.</summary>
    public PresentationRoom Room { get; set; } = null!;
    /// <summary>Zespół projektowy prezentujący w tym terminie.</summary>
    public ProjectTeam? Team { get; set; }
    /// <summary>Członkowie komisji przypisani do oceny pokazu w tym terminie.</summary>
    public ICollection<PresentationSlotJuryMember> JuryMembers { get; set; } = new List<PresentationSlotJuryMember>();
}
