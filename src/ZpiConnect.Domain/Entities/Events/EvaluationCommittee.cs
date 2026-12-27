using ZpiConnect.Domain.Entities.Users;
namespace ZpiConnect.Domain.Entities.Events;

/// <summary>
/// Reprezentuje komisję oceniającą powołaną dla konkretnej edycji ZPI.
/// </summary>
public class EvaluationCommittee
{
    /// <summary>Unikalny identyfikator komisji oceniającej.</summary>
    public int Id { get; set; }
    /// <summary>Identyfikator edycji ZPI, dla której powołano komisję.</summary>
    public required int EditionId { get; set; }
    /// <summary>Identyfikator przypisania roli przewodniczącego komisji.</summary>
    public required int ChairId { get; set; }

    /// <summary>Powiązana edycja ZPI.</summary>
    public ZpiEdition Edition { get; set; } = null!;
    /// <summary>Przewodniczący komisji oceniającej.</summary>
    public UserRole Chair { get; set; } = null!;
    /// <summary>Lista członków należących do tej komisji.</summary>
    public ICollection<CommitteeMember> CommitteeMembers { get; set; } = new List<CommitteeMember>();
}
