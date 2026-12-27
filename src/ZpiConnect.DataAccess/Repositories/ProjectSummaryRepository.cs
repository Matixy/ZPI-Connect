using Microsoft.EntityFrameworkCore;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Projects;

namespace ZpiConnect.DataAccess.Repositories;

/// <summary>
/// Repozytorium obsługujące odczyt i zapis fiszek projektowych oraz słownika technologii w bazie danych.
/// </summary>
public class ProjectSummaryRepository : IProjectSummaryRepository
{
    private readonly ZpiDbContext _context;

    /// <summary>
    /// Tworzy instancję repozytorium z wstrzykniętym kontekstem bazy danych.
    /// </summary>
    /// <param name="context">Kontekst EF Core dla bazy ZPI Connect.</param>
    public ProjectSummaryRepository(ZpiDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Pobiera fiszkę projektową wraz z przypisanymi do niej technologiami dla podanego projektu.
    /// </summary>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <param name="trackChanges">Określa, czy EF Core ma śledzić zmiany encji pod kątem późniejszego zapisu.</param>
    /// <returns>Fiszka projektowa lub wartość null, jeśli projekt nie ma jeszcze fiszki.</returns>
    public async Task<ProjectSummary?> GetByProjectIdAsync(int projectId, bool trackChanges = false)
    {
        IQueryable<ProjectSummary> query = _context.ProjectSummaries.Include(s => s.SummaryTechnologies).ThenInclude(st => st.Technology);

        if (!trackChanges)
        {
            query = query.AsNoTracking();
        }

        return await query.FirstOrDefaultAsync(s => s.ProjectId == projectId);
    }

    /// <summary>
    /// Pobiera wszystkie dostępne technologie ze słownika, posortowane alfabetycznie.
    /// </summary>
    /// <returns>Lista wszystkich technologii dostępnych w systemie.</returns>
    public async Task<List<Technology>> GetAllTechnologiesAsync()
    {
        return await _context.Technologies.AsNoTracking().OrderBy(t => t.Name).ToListAsync();
    }

    /// <summary>
    /// Wyszukuje w bazie technologie pasujące do podanych nazw bez rozróżniania wielkości liter.
    /// </summary>
    /// <param name="names">Kolekcja nazw technologii do sprawdzenia.</param>
    /// <returns>Lista istniejących technologii znalezionych w bazie danych.</returns>
    public async Task<List<Technology>> FindTechnologiesByNamesAsync(IEnumerable<string> names)
    {
        var lowerNames = names.Select(n => n.Trim().ToLower()).Where(n => n.Length > 0).Distinct().ToList();

        if (lowerNames.Count == 0)
        {
            return new List<Technology>();
        }

        return await _context.Technologies.Where(t => lowerNames.Contains(t.Name.ToLower())).ToListAsync();
    }

    /// <summary>
    /// Dodaje nową fiszkę projektową do kontekstu bazy danych.
    /// </summary>
    /// <param name="summary">Nowa fiszka projektowa do zapisania.</param>
    public async Task AddSummaryAsync(ProjectSummary summary)
    {
        await _context.ProjectSummaries.AddAsync(summary);
    }

    /// <summary>
    /// Dodaje kolekcję nowych technologii do słownika w kontekście bazy danych.
    /// </summary>
    /// <param name="technologies">Kolekcja nowych technologii do dodania.</param>
    public async Task AddTechnologiesAsync(IEnumerable<Technology> technologies)
    {
        await _context.Technologies.AddRangeAsync(technologies);
    }

    /// <summary>
    /// Zapisuje wszystkie oczekujące zmiany w bazie danych w ramach jednej transakcji.
    /// </summary>
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
