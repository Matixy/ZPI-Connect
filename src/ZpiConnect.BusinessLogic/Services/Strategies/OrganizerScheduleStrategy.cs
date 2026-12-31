using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Events;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.BusinessLogic.Services.Strategies;

/// <summary>
/// Strategia odczytu harmonogramu dla Organizatora ZPI (pełny wgląd i przycisk edycji).
/// </summary>
public class OrganizerScheduleStrategy : IScheduleAccessStrategy
{
    /// <inheritdoc />
    public bool CanHandle(UserContextDto user) => user.Roles.Contains(RoleNames.ZPI_ORGANIZER);

    /// <inheritdoc />
    public bool CanEditSchedule => true;

    /// <inheritdoc />
    public bool ShowTeamAndTopicColumns => true;

    /// <inheritdoc />
    public Task<List<PresentationSlot>> LoadSlotsAsync(
        int editionId,
        int userId,
        IScheduleRepository scheduleRepository) =>
        scheduleRepository.GetSlotsForOrganizerAsync(editionId);
}
