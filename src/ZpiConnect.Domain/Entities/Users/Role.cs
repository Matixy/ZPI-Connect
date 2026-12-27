namespace ZpiConnect.Domain.Entities.Users;

/// <summary>
/// Reprezentuje rolę użytkownika ze słownika ról systemu.
/// </summary>
public class Role
{
    /// <summary>Unikalny identyfikator roli.</summary>
    public int Id { get; set; }
    /// <summary>Unikalna nazwa roli.</summary>
    public required string Name { get; set; }

    /// <summary>Lista przypisań tej roli do użytkowników.</summary>
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
