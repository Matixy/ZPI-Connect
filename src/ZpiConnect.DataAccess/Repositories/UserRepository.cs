using Microsoft.EntityFrameworkCore;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Users;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.DataAccess.Repositories;

/// <summary>
/// Implementacja repozytorium użytkowników oparta o Entity Framework Core.
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly ZpiDbContext _context;

    /// <summary>
    /// Tworzy instancję repozytorium użytkowników.
    /// </summary>
    /// <param name="context">Kontekst bazy danych EF Core.</param>
    public UserRepository(ZpiDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<List<User>> GetAllWithRolesAsync()
    {
        return await _context.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<User?> GetByIdWithRolesAsync(int userId)
    {
        return await _context.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.TeamMember)
            .FirstOrDefaultAsync(u => u.Id == userId);
    }

    /// <inheritdoc />
    public async Task<bool> UpdateInterfaceLanguageAsync(int userId, InterfaceLanguage language)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
        {
            return false;
        }

        user.InterfaceLanguage = language;
        await _context.SaveChangesAsync();
        return true;
    }
}
