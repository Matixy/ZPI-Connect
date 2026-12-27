using Microsoft.EntityFrameworkCore;
using ZpiConnect.DataAccess;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Events;
using ZpiConnect.Domain.Entities.Projects;
using ZpiConnect.Domain.Entities.Users;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.DataAccess.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly ZpiDbContext _context;

    public ProjectRepository(ZpiDbContext context)
    {
        _context = context;
    }

    public Task<ZpiEdition?> GetActiveEditionAsync()
    {
        return _context.ZpiEditions.AsNoTracking().OrderByDescending(e => e.AcademicYear).FirstOrDefaultAsync();
    }

    public async Task<ProjectFile?> GetFileMaterialAsync(int projectId, MaterialType materialType)
    {
        var projectFile = await _context.ProjectFiles.AsNoTracking().Include(f => f.FileFormat).Where(f => f.ProjectId == projectId && f.MaterialType == materialType).FirstOrDefaultAsync();
        return projectFile;
    }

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

    public async Task<Project?> GetProjectForTeamMemberAsync(int userId)
    {
        var project = await _context.Projects.AsNoTracking().Include(p => p.Team).ThenInclude(t => t.Edition).Where(p => p.Team.Members.Any(m => m.UserRole.UserId == userId)).FirstOrDefaultAsync();
        return project;
    }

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

    public async Task<List<Project>> GetProjectsForSupervisorAsync(int userId, int editionId)
    {
        var projects = await _context.Projects.AsNoTracking().Include(p => p.Team).ThenInclude(t => t.Edition).Where(p => p.Team.Supervisor.UserId == userId && p.Team.EditionId == editionId).OrderBy(p => p.Team.Name).ToListAsync();
        return projects;
    }
}