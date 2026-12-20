using ZpiConnect.Domain.Enums;
namespace ZpiConnect.Domain.Entities.Users;

public class Role
{
    public int Id { get; set; }
    public required string Name { get; set; }


    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}