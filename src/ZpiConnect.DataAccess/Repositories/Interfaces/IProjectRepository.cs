using ZpiConnect.Domain.Entities.Events;
using ZpiConnect.Domain.Entities.Projects;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.DataAccess.Repositories.Interfaces;

public interface IProjectRepository
{
    Task<Project?> GetProjectForTeamMemberAsync(int userId);
    Task<List<Project>> GetProjectsForSupervisorAsync(int userId, int editionId);
    Task<List<Project>> GetProjectsForCommissionMemberAsync(int userId, int editionId);
    Task<Project?> GetProjectByIdWithMaterialsAsync(int projectId);
    Task<ProjectFile?> GetFileMaterialAsync(int projectId, MaterialType materialType);

    Task<ZpiEdition?> GetActiveEditionAsync();
}
