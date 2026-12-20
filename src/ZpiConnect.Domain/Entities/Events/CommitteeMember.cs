using ZpiConnect.Domain.Entities.Users;

namespace ZpiConnect.Domain.Entities.Events;

public class CommitteeMember
{
    public int CommitteeId { get; set; }
    public int CommissionMemberId { get; set; }

    public EvaluationCommittee Committee { get; set; } = null!;
    public UserRole CommissionMember { get; set; } = null!;
}
