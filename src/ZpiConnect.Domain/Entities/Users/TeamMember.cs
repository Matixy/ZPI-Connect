using ZpiConnect.Domain.Entities.Projects;
namespace ZpiConnect.Domain.Entities.Users;

/// <summary>
/// Reprezentuje studenta będącego członkiem zespołu projektowego.
/// </summary>
public class TeamMember
{
    /// <summary>Identyfikator przypisania roli użytkownika stanowiący klucz główny.</summary>
    public int UserRoleId { get; set; }
    /// <summary>Identyfikator zespołu projektowego.</summary>
    public int TeamId { get; set; }
    /// <summary>Unikalny numer indeksu studenta.</summary>
    public required string StudentIndex { get; set; }

    /// <summary>Powiązane przypisanie roli użytkownika.</summary>
    public UserRole UserRole { get; set; } = null!;
    /// <summary>Zespół projektowy, do którego należy student.</summary>
    public ProjectTeam Team { get; set; } = null!;
}
