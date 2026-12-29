using ZpiConnect.Domain.Enums;

namespace ZpiConnect.BusinessLogic.DTOs.Common;

/// <summary>
/// Dane aktywnej sesji zalogowanego użytkownika przechowywane w sesji HTTP.
/// </summary>
public class UserSessionDto
{
    /// <summary>Identyfikator zalogowanego użytkownika.</summary>
    public required int UserId { get; init; }
    /// <summary>Imię użytkownika.</summary>
    public required string FirstName { get; init; }
    /// <summary>Nazwisko użytkownika.</summary>
    public required string LastName { get; init; }
    /// <summary>Uczelniany adres e-mail użytkownika.</summary>
    public required string Email { get; init; }
    /// <summary>Nazwa głównej roli przypisanej do konta.</summary>
    public required string PrimaryRole { get; init; }
    /// <summary>Preferowany język interfejsu użytkownika.</summary>
    public InterfaceLanguage InterfaceLanguage { get; set; } = InterfaceLanguage.Polish;

    /// <summary>Pełne imię i nazwisko użytkownika.</summary>
    public string FullName => $"{FirstName} {LastName}";

    /// <summary>Inicjały użytkownika wyświetlane w awatarze panelu bocznego.</summary>
    public string Initials =>
        $"{(FirstName.Length > 0 ? FirstName[0] : '?')}{(LastName.Length > 0 ? LastName[0] : '?')}".ToUpperInvariant();

    /// <summary>Określa, czy użytkownik pełni rolę organizatora ZPI.</summary>
    public bool IsOrganizer => PrimaryRole == RoleNames.ZPI_ORGANIZER;
    /// <summary>Określa, czy użytkownik pełni rolę członka zespołu projektowego.</summary>
    public bool IsTeamMember => PrimaryRole == RoleNames.TEAM_MEMBER;
    /// <summary>Określa, czy użytkownik pełni rolę opiekuna zespołów.</summary>
    public bool IsSupervisor => PrimaryRole == RoleNames.SUPERVISOR;
    /// <summary>Określa, czy użytkownik jest członkiem lub przewodniczącym komisji.</summary>
    public bool IsCommissionMemberOrChair =>
        PrimaryRole == RoleNames.COMMISSION_MEMBER || PrimaryRole == RoleNames.COMMISSION_CHAIR;
    /// <summary>Określa, czy użytkownik jest przewodniczącym komisji.</summary>
    public bool IsCommissionChair => PrimaryRole == RoleNames.COMMISSION_CHAIR;

    /// <summary>
    /// Mapuje sesję na obiekt UserContextDto wykorzystywany przez serwisy domenowe.
    /// </summary>
    /// <returns>Kontekst użytkownika dla warstwy logiki biznesowej.</returns>
    public UserContextDto ToUserContext() => new()
    {
        UserId = UserId,
        Roles = new[] { PrimaryRole }
    };
}
