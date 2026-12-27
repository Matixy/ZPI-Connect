using ZpiConnect.Domain.Enums;
namespace ZpiConnect.Domain.Entities.Users;

/// <summary>
/// Reprezentuje uwierzytelnionego użytkownika aplikacji ZPI Connect.
/// </summary>
public class User
{
    /// <summary>Unikalny identyfikator użytkownika.</summary>
    public int Id { get; set; }
    /// <summary>Imię użytkownika.</summary>
    public required string FirstName { get; set; }
    /// <summary>Nazwisko użytkownika.</summary>
    public required string LastName { get; set; }
    /// <summary>Uczelniany adres e-mail użytkownika.</summary>
    public required string Email { get; set; }
    /// <summary>Preferowany język interfejsu użytkownika.</summary>
    public InterfaceLanguage InterfaceLanguage { get; set; } = InterfaceLanguage.Polish;

    /// <summary>Lista ról przypisanych do użytkownika.</summary>
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
