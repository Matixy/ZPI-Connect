using ZpiConnect.Domain.Entities.Projects;
namespace ZpiConnect.Domain.Entities.Users;

public class TeamMember
{
    public int UserRoleId { get; set; }
    public int TeamId { get; set; }
    public required string StudentIndex { get; set; }


    public UserRole UserRole { get; set; } = null!;
    public ProjectTeam Team { get; set; } = null!;
}