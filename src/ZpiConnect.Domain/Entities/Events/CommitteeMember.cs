using ZpiConnect.Domain.Entities.Users;

namespace ZpiConnect.Domain.Entities.Events;

/// <summary>
/// Reprezentuje przynależność członka komisji do konkretnej komisji oceniającej.
/// </summary>
public class CommitteeMember
{
    /// <summary>Identyfikator komisji oceniającej.</summary>
    public int CommitteeId { get; set; }
    /// <summary>Identyfikator przypisania roli członka komisji.</summary>
    public int CommissionMemberId { get; set; }

    /// <summary>Komisja oceniająca, do której należy juror.</summary>
    public EvaluationCommittee Committee { get; set; } = null!;
    /// <summary>Przypisanie roli członka komisji.</summary>
    public UserRole CommissionMember { get; set; } = null!;
}
