using Microsoft.EntityFrameworkCore;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.DataAccess.Repositories;

/// <summary>
/// Implementacja repozytorium harmonogramu oparta o Entity Framework Core.
/// </summary>
public class ScheduleRepository : IScheduleRepository
{
    private readonly ZpiDbContext _context;

    /// <summary>
    /// Tworzy instancję repozytorium harmonogramu.
    /// </summary>
    /// <param name="context">Kontekst bazy danych EF Core.</param>
    public ScheduleRepository(ZpiDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<List<PresentationSlot>> GetSlotsForOrganizerAsync(int editionId)
    {
        return await BaseSlotQuery()
            .Where(s => s.Schedule.EditionId == editionId)
            .OrderBy(s => s.StartTime)
            .ThenBy(s => s.Room.Building)
            .ThenBy(s => s.Room.RoomNumber)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<List<PresentationSlot>> GetSlotsForTeamMemberAsync(int editionId, int userId)
    {
        return await BaseSlotQuery()
            .Where(s => s.Schedule.EditionId == editionId
                        && s.Team != null
                        && s.Team.Members.Any(m => m.UserRole.UserId == userId))
            .OrderBy(s => s.StartTime)
            .ThenBy(s => s.Room.Building)
            .ThenBy(s => s.Room.RoomNumber)
            .ToListAsync();
    }
    /// <inheritdoc />
    public async Task<List<PresentationSlot>> GetSlotsForCommissionMemberAsync(int editionId, int userId)
    {
        return await BaseSlotQuery()
            .Where(s => s.Schedule.EditionId == editionId
                        && s.Team != null
                        && s.JuryMembers.Any(jm => jm.CommissionMember.UserId == userId))
            .OrderBy(s => s.StartTime)
            .ThenBy(s => s.Room.Building)
            .ThenBy(s => s.Room.RoomNumber)
            .ToListAsync();
    }

    /// <summary>
    /// Buduje bazowe zapytanie odczytu terminów pokazów
    /// wraz z dołączeniem harmonogramu, sali, zespołu, projektu oraz przypisanych członków komisji.
    /// Relacja do zespołu i projektu jest opcjonalna (LEFT JOIN), dzięki czemu terminy bez przypisanego
    /// zespołu są bezpiecznie zwracane dla Organizatora ZPI.
    /// </summary>
    /// <returns>Zapytanie IQueryable gotowe do dalszego filtrowania według roli użytkownika.</returns>
    private IQueryable<PresentationSlot> BaseSlotQuery() =>
        _context.PresentationSlots
            .AsNoTracking()
            .Include(s => s.Schedule)
            .Include(s => s.Room)
            .Include(s => s.Team!)
            .ThenInclude(t => t.Project)
            .Include(s => s.JuryMembers)
            .ThenInclude(jm => jm.CommissionMember)
            .ThenInclude(ur => ur.User);
}
