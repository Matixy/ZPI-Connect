using ZpiConnect.Domain.Entities.Events;
using ZpiConnect.Domain.Entities.Users;

namespace ZpiConnect.Domain.Entities.Projects;

/// <summary>
/// Reprezentuje zespół projektowy studentów w danej edycji ZPI.
/// </summary>
public class ProjectTeam
{
    /// <summary>Unikalny identyfikator zespołu projektowego.</summary>
    public int Id { get; set; }
    /// <summary>Identyfikator edycji ZPI, do której należy zespół.</summary>
    public int EditionId { get; set; }
    /// <summary>Identyfikator przypisania roli opiekuna zespołu.</summary>
    public int SupervisorId { get; set; }
    /// <summary>Nazwa zespołu projektowego w ramach edycji.</summary>
    public required string Name { get; set; }

    /// <summary>Edycja ZPI, w której zespół realizuje projekt.</summary>
    public ZpiEdition Edition { get; set; } = null!;
    /// <summary>Opiekun nadzorujący pracę zespołu.</summary>
    public UserRole Supervisor { get; set; } = null!;
    /// <summary>Lista studentów należących do zespołu.</summary>
    public ICollection<TeamMember> Members { get; set; } = new List<TeamMember>();
    /// <summary>Projekt realizowany przez zespół.</summary>
    public Project? Project { get; set; }
    /// <summary>Termin pokazu przypisany zespołowi w harmonogramie.</summary>
    public PresentationSlot? PresentationSlot { get; set; }
}
