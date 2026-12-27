using ZpiConnect.Domain.Entities.Projects;

namespace ZpiConnect.DataAccess.Repositories.Interfaces;

public interface IProjectSummaryRepository
{
    Task<ProjectSummary?> GetByProjectIdAsync(int projectId, bool trackChanges = false);
    Task<List<Technology>> GetAllTechnologiesAsync();
    Task<List<Technology>> FindTechnologiesByNamesAsync(IEnumerable<string> names);
    Task AddSummaryAsync(ProjectSummary summary);
    Task AddTechnologiesAsync(IEnumerable<Technology> technologies);
    Task SaveChangesAsync();

}
