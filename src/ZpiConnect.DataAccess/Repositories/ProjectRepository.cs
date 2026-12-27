using Microsoft.EntityFrameworkCore;
using ZpiConnect.DataAccess;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Events;
using ZpiConnect.Domain.Entities.Projects;
using ZpiConnect.Domain.Entities.Users;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.DataAccess.Repositories;

/// <summary>
/// Repozytorium zapewniające dostęp do projektów, materiałów projektowych oraz aktywnej edycji ZPI w bazie danych.
/// </summary>
public class ProjectRepository : IProjectRepository
{
    private readonly ZpiDbContext _context;

    /// <summary>
    /// Tworzy instancję repozytorium z wstrzykniętym kontekstem bazy danych.
    /// </summary>
    /// <param name="context">Kontekst EF Core dla bazy ZPI Connect.</param>
    public ProjectRepository(ZpiDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Pobiera najnowszą aktywną edycję kursu ZPI na podstawie roku akademickiego.
    /// </summary>
    /// <returns>Aktywna edycja ZPI lub wartość null, jeśli w bazie nie ma żadnej edycji.</returns>
    public Task<ZpiEdition?> GetActiveEditionAsync()
    {
        return _context.ZpiEditions.AsNoTracking().OrderByDescending(e => e.AcademicYear).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Pobiera plikowy materiał projektowy (plakat lub prezentację) wraz z jego formatem pliku.
    /// </summary>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <param name="materialType">Rodzaj materiału projektowego do odczytania.</param>
    /// <returns>Plik projektowy lub wartość null, jeśli dany materiał nie został jeszcze przesłany.</returns>
    public async Task<ProjectFile?> GetFileMaterialAsync(int projectId, MaterialType materialType)
    {
        var projectFile = await _context.ProjectFiles.AsNoTracking().Include(f => f.FileFormat).Where(f => f.ProjectId == projectId && f.MaterialType == materialType).FirstOrDefaultAsync();
        return projectFile;
    }

    /// <summary>
    /// Pobiera projekt wraz z zespołem, edycją ZPI, materiałami oraz danymi osób uprawnionych do podglądu.
    /// </summary>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <returns>Projekt z załadowanymi relacjami lub wartość null, jeśli projekt nie istnieje.</returns>
    public async Task<Project?> GetProjectByIdWithMaterialsAsync(int projectId)
    {
        var project = await _context.Projects.AsNoTracking()
                                            .Include(p => p.Team).ThenInclude(t => t.Edition)
                                            .Include(p => p.Team).ThenInclude(t => t.Supervisor)
                                            .Include(p => p.Team).ThenInclude(t => t.Members).ThenInclude(m => m.UserRole)
                                            .Include(p => p.Team).ThenInclude(t => t.PresentationSlot!).ThenInclude(ps => ps.JuryMembers).ThenInclude(jm => jm.CommissionMember)
                                            .Include(p => p.Materials)
                                            .FirstOrDefaultAsync(p => p.Id == projectId);
        return project;
    }

    /// <summary>
    /// Pobiera projekt przypisany do studenta będącego członkiem zespołu projektowego.
    /// </summary>
    /// <param name="userId">Identyfikator zalogowanego użytkownika.</param>
    /// <returns>Projekt studenta lub wartość null, jeśli student nie należy do żadnego zespołu z projektem.</returns>
    public async Task<Project?> GetProjectForTeamMemberAsync(int userId)
    {
        var project = await _context.Projects.AsNoTracking().Include(p => p.Team).ThenInclude(t => t.Edition).Where(p => p.Team.Members.Any(m => m.UserRole.UserId == userId)).FirstOrDefaultAsync();
        return project;
    }

    /// <summary>
    /// Pobiera listę projektów przypisanych członkowi komisji w harmonogramie wybranej edycji ZPI.
    /// </summary>
    /// <param name="userId">Identyfikator zalogowanego członka komisji.</param>
    /// <param name="editionId">Identyfikator edycji ZPI.</param>
    /// <returns>Lista projektów posortowana według nazwy zespołu.</returns>
    public async Task<List<Project>> GetProjectsForCommissionMemberAsync(int userId, int editionId)
    {
        var projects = await _context.Projects.AsNoTracking().Include(p => p.Team).ThenInclude(t => t.Edition)
                                            .Where(p => p.Team.PresentationSlot != null && p.Team.PresentationSlot.JuryMembers
                                                .Any(jm => jm.CommissionMember.UserId == userId) && p.Team.EditionId == editionId
                                            )
                                            .OrderBy(p => p.Team.Name)
                                            .ToListAsync();
        return projects;
    }

    /// <summary>
    /// Pobiera listę projektów nadzorowanych przez opiekuna w wybranej edycji ZPI.
    /// </summary>
    /// <param name="userId">Identyfikator zalogowanego opiekuna.</param>
    /// <param name="editionId">Identyfikator edycji ZPI.</param>
    /// <returns>Lista projektów posortowana według nazwy zespołu.</returns>
    public async Task<List<Project>> GetProjectsForSupervisorAsync(int userId, int editionId)
    {
        var projects = await _context.Projects.AsNoTracking().Include(p => p.Team).ThenInclude(t => t.Edition).Where(p => p.Team.Supervisor.UserId == userId && p.Team.EditionId == editionId).OrderBy(p => p.Team.Name).ToListAsync();
        return projects;
    }
}