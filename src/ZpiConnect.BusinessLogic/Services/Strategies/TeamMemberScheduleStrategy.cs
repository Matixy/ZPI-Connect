using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.BusinessLogic.Services.Strategies;

/// <summary>
/// Strategia odczytu harmonogramu dla Członka zespołu (wyłącznie własny termin, 3 kolumny).
/// </summary>
public class TeamMemberScheduleStrategy : IScheduleAccessStrategy
{
    /// <inheritdoc />
    public bool CanHandle(UserContextDto user) => user.IsTeamMember;

    /// <inheritdoc />
    public bool CanEditSchedule => false;

    /// <inheritdoc />
    public bool ShowTeamAndTopicColumns => false;

    /// <inheritdoc />
    public Task<List<PresentationSlot>> LoadSlotsAsync(
        int editionId,
        int userId,
        IScheduleRepository scheduleRepository) =>
        scheduleRepository.GetSlotsForTeamMemberAsync(editionId, userId);
}
