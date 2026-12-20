using ZpiConnect.Domain.Enums;
namespace ZpiConnect.Domain.Entities.Users;

public class User
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public InterfaceLanguage InterfaceLanguage { get; set; } = InterfaceLanguage.Polish;


    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}