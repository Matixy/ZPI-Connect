using Microsoft.EntityFrameworkCore;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.DataAccess.Repositories;

/// <summary>
/// Implementacja repozytorium edycji ZPI oparta o Entity Framework Core.
/// </summary>
public class ZpiEditionRepository : IZpiEditionRepository
{
    private readonly ZpiDbContext _context;

    /// <summary>
    /// Tworzy instancję repozytorium edycji ZPI.
    /// </summary>
    /// <param name="context">Kontekst bazy danych EF Core.</param>
    public ZpiEditionRepository(ZpiDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<List<ZpiEdition>> GetAllAsync()
    {
        return await _context.ZpiEditions
            .AsNoTracking()
            .OrderByDescending(e => e.AcademicYear)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<ZpiEdition?> GetByIdAsync(int id)
    {
        return await _context.ZpiEditions
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    /// <inheritdoc />
    public async Task<ZpiEdition?> GetActiveEditionAsync()
    {
        return await _context.ZpiEditions
            .AsNoTracking()
            .OrderByDescending(e => e.AcademicYear)
            .FirstOrDefaultAsync();
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByAcademicYearAsync(string academicYear)
    {
        return await _context.ZpiEditions
            .AnyAsync(e => e.AcademicYear == academicYear);
    }

    /// <inheritdoc />
    public async Task AddAsync(ZpiEdition edition)
    {
        await _context.ZpiEditions.AddAsync(edition);
    }

    /// <inheritdoc />
    public void Update(ZpiEdition edition)
    {
        _context.ZpiEditions.Update(edition);
    }

    /// <inheritdoc />
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
