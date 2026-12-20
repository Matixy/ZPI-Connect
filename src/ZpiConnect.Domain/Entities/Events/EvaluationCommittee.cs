using ZpiConnect.Domain.Entities.Users;
namespace ZpiConnect.Domain.Entities.Events;

public class EvaluationCommittee
{
    public int Id { get; set; }
    public required int EditionId { get; set; }
    public required int ChairId { get; set; }


    public ZpiEdition Edition { get; set; } = null!;
    public UserRole Chair { get; set; } = null!;
    public ICollection<CommitteeMember> CommitteeMembers { get; set; } = new List<CommitteeMember>();

}