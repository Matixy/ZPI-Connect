using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.Services.Interfaces;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.BusinessLogic.Services;

/// <summary>
/// Implementacja serwisu Mock SSO korzystająca z repozytorium użytkowników.
/// </summary>
public class MockAuthService : IMockAuthService
{
    private readonly IUserRepository _userRepository;

    /// <summary>
    /// Tworzy instancję serwisu Mock SSO.
    /// </summary>
    /// <param name="userRepository">Repozytorium użytkowników.</param>
    public MockAuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    /// <inheritdoc />
    public async Task<List<MockAccountDto>> GetAvailableAccountsAsync()
    {
        var users = await _userRepository.GetAllWithRolesAsync();

        return users
            .Select(u => new
            {
                User = u,
                RoleName = u.UserRoles.FirstOrDefault()?.Role.Name
            })
            .Where(x => x.RoleName is not null)
            .Select(x => new MockAccountDto
            {
                UserId = x.User.Id,
                FullName = $"{x.User.FirstName} {x.User.LastName}",
                Email = x.User.Email,
                RoleName = x.RoleName!,
                InterfaceLanguage = x.User.InterfaceLanguage
            })
            .OrderBy(a => GetRoleSortOrder(a.RoleName))
            .ThenBy(a => a.FullName)
            .ToList();
    }

    /// <inheritdoc />
    public async Task<OperationResult<UserSessionDto>> SignInAsync(int userId)
    {
        var user = await _userRepository.GetByIdWithRolesAsync(userId);
        if (user is null)
        {
            return OperationResult<UserSessionDto>.NotFound("Wybrane konto testowe nie istnieje.");
        }

        var roleName = user.UserRoles.FirstOrDefault()?.Role.Name;
        if (string.IsNullOrWhiteSpace(roleName))
        {
            return OperationResult<UserSessionDto>.ValidationFailed("Wybrane konto nie ma przypisanej żadnej roli.");
        }

        var session = new UserSessionDto
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            PrimaryRole = roleName,
            InterfaceLanguage = user.InterfaceLanguage
        };

        return OperationResult<UserSessionDto>.Ok(session);
    }

    /// <inheritdoc />
    public async Task<OperationResult<bool>> ChangeLanguageAsync(int userId, InterfaceLanguage language)
    {
        var updated = await _userRepository.UpdateInterfaceLanguageAsync(userId, language);
        return updated
            ? OperationResult<bool>.Ok(true)
            : OperationResult<bool>.NotFound("Nie znaleziono użytkownika do aktualizacji języka.");
    }

    private static int GetRoleSortOrder(string roleName) => roleName switch
    {
        RoleNames.ZPI_ORGANIZER => 1,
        RoleNames.SUPERVISOR => 2,
        RoleNames.COMMISSION_CHAIR => 3,
        RoleNames.COMMISSION_MEMBER => 4,
        RoleNames.TEAM_MEMBER => 5,
        _ => 6
    };
}
