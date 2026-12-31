using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.Services.Interfaces;
using ZpiConnect.DataAccess.Repositories.Interfaces;

namespace ZpiConnect.BusinessLogic.Services;

/// <summary>
/// Implementacja serwisu Pulpitu reużywająca IZpiEditionRepository oraz IScheduleService (wzorzec Strategy).
/// </summary>
public class DashboardService : IDashboardService
{
    private readonly IZpiEditionRepository _editionRepository;
    private readonly IScheduleService _scheduleService;
    private readonly TimeProvider _timeProvider;

    /// <summary>
    /// Tworzy instancję serwisu Pulpitu.
    /// </summary>
    /// <param name="editionRepository">Repozytorium edycji ZPI.</param>
    /// <param name="scheduleService">Serwis odczytu harmonogramu per rola.</param>
    /// <param name="timeProvider">Dostawca bieżącego czasu UTC.</param>
    public DashboardService(
        IZpiEditionRepository editionRepository,
        IScheduleService scheduleService,
        TimeProvider timeProvider)
    {
        _editionRepository = editionRepository;
        _scheduleService = scheduleService;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<ActiveEditionSummaryDto> GetDashboardSummaryAsync(UserContextDto user)
    {
        var activeEdition = await _editionRepository.GetActiveEditionAsync();
        var showNextPresentation = user.IsTeamMember || user.IsCommissionMemberOrChair;

        DateTimeOffset? nextStart = null;
        string? nextRoom = null;

        if (activeEdition is not null && showNextPresentation)
        {
            var scheduleResult = await _scheduleService.GetScheduleAsync(user, activeEdition.Id);
            if (scheduleResult.IsSuccess && scheduleResult.Data is not null)
            {
                var nowUtc = _timeProvider.GetUtcNow();
                // Sloty z ScheduleService są już posortowane chronologicznie po StartTime.
                var nextSlot = scheduleResult.Data.Slots.FirstOrDefault(s => s.StartTime >= nowUtc);
                if (nextSlot is not null)
                {
                    nextStart = nextSlot.StartTime;
                    nextRoom = nextSlot.RoomDisplay;
                }
            }
        }

        return new ActiveEditionSummaryDto
        {
            AcademicYear = activeEdition?.AcademicYear,
            MaterialsDeadline = activeEdition?.MaterialsDeadline,
            ShowNextPresentation = showNextPresentation,
            NextPresentationStartTime = nextStart,
            NextPresentationRoomDisplay = nextRoom
        };
    }
}
