using ZpiConnect.Domain.Entities.Projects;
namespace ZpiConnect.Domain.Entities.Events;

public class ZpiEdition
{
    public int Id { get; set; }
    public required string AcademicYear { get; set; }
    public required DateTimeOffset MaterialsDeadline { get; set; }
    public required DateTimeOffset GradesDeadline { get; set; }


    public ICollection<ProjectTeam> Teams { get; set; } = new List<ProjectTeam>();
    public EvaluationCommittee? EvaluationCommittee { get; set; }
    public EventSchedule? EventSchedule { get; set; }

}