using ZpiConnect.Domain.Enums;

namespace ZpiConnect.BusinessLogic.DTOs.Common;

/// <summary>
/// Dane konta testowego prezentowane na ekranie wyboru użytkownika (Mock SSO).
/// </summary>
public class MockAccountDto
{
    /// <summary>Identyfikator użytkownika w bazie danych.</summary>
    public required int UserId { get; init; }
    /// <summary>Imię i nazwisko użytkownika.</summary>
    public required string FullName { get; init; }
    /// <summary>Uczelniany adres e-mail użytkownika.</summary>
    public required string Email { get; init; }
    /// <summary>Nazwa przypisanej roli roboczej.</summary>
    public required string RoleName { get; init; }
    /// <summary>Preferowany język interfejsu zapisany w bazie.</summary>
    public InterfaceLanguage InterfaceLanguage { get; init; } = InterfaceLanguage.Polish;
}
