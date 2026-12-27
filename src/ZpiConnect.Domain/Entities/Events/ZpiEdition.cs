using ZpiConnect.Domain.Entities.Projects;
namespace ZpiConnect.Domain.Entities.Events;

/// <summary>
/// Reprezentuje pojedynczą edycję kursu ZPI w danym roku akademickim.
/// </summary>
public class ZpiEdition
{
    /// <summary>Unikalny identyfikator edycji ZPI.</summary>
    public int Id { get; set; }
    /// <summary>Unikalna nazwa roku akademickiego, na przykład "2026/2027".</summary>
    public required string AcademicYear { get; set; }
    /// <summary>Termin graniczny na przesyłanie i edycję materiałów projektowych.</summary>
    public required DateTimeOffset MaterialsDeadline { get; set; }
    /// <summary>Termin graniczny na wystawienie ocen przez komisję.</summary>
    public required DateTimeOffset GradesDeadline { get; set; }

    /// <summary>Zespoły projektowe biorące udział w tej edycji.</summary>
    public ICollection<ProjectTeam> Teams { get; set; } = new List<ProjectTeam>();
    /// <summary>Komisja oceniająca powołana dla tej edycji.</summary>
    public EvaluationCommittee? EvaluationCommittee { get; set; }
    /// <summary>Harmonogram wydarzenia ZPI-Day dla tej edycji.</summary>
    public EventSchedule? EventSchedule { get; set; }
}
