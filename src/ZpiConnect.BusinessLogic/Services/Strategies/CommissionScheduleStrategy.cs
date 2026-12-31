using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.BusinessLogic.Services.Strategies;

/// <summary>
/// Strategia odczytu harmonogramu dla Członka komisji oraz Przewodniczącego komisji.
/// </summary>
public class CommissionScheduleStrategy : IScheduleAccessStrategy
{
    /// <inheritdoc />
    public bool CanHandle(UserContextDto user) => user.IsCommissionMemberOrChair;

    /// <inheritdoc />
    public bool CanEditSchedule => false;

    /// <inheritdoc />
    public bool ShowTeamAndTopicColumns => true;

    /// <inheritdoc />
    public Task<List<PresentationSlot>> LoadSlotsAsync(
        int editionId,
        int userId,
        IScheduleRepository scheduleRepository) =>
        scheduleRepository.GetSlotsForCommissionMemberAsync(editionId, userId);
}
