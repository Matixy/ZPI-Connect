using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.DTOs.Schedule;
using ZpiConnect.BusinessLogic.Services.Interfaces;
using ZpiConnect.BusinessLogic.Services.Strategies;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.BusinessLogic.Services;

/// <summary>
/// Implementacja logiki biznesowej dla przypadku użycia R odczyt harmonogramu,
/// wykorzystująca wzorzec Strategy do filtrowania i konfiguracji kolumn per rola.
/// </summary>
public class ScheduleService : IScheduleService
{
    private readonly IZpiEditionRepository _editionRepository;
    private readonly IScheduleRepository _scheduleRepository;
    private readonly IEnumerable<IScheduleAccessStrategy> _strategies;

    /// <summary>
    /// Tworzy instancję serwisu odczytu harmonogramu.
    /// </summary>
    /// <param name="editionRepository">Repozytorium edycji ZPI.</param>
    /// <param name="scheduleRepository">Repozytorium terminów pokazów.</param>
    /// <param name="strategies">Zarejestrowane strategie dostępu dla poszczególnych ról.</param>
    public ScheduleService(
        IZpiEditionRepository editionRepository,
        IScheduleRepository scheduleRepository,
        IEnumerable<IScheduleAccessStrategy> strategies)
    {
        _editionRepository = editionRepository;
        _scheduleRepository = scheduleRepository;
        _strategies = strategies;
    }

    /// <inheritdoc />
    public async Task<OperationResult<ScheduleViewDto>> GetScheduleAsync(UserContextDto user, int? editionId = null)
    {
        var strategy = _strategies.FirstOrDefault(s => s.CanHandle(user));
        // jezeli rola nie ma zadnej strategi- nie ma dostepu do harmonogramu
        if (strategy is null)
        {
            return OperationResult<ScheduleViewDto>.Forbidden(ScheduleErrorKeys.ACCESS_DENIED);
        }

        var allEditions = await _editionRepository.GetAllAsync();
        var editionOptions = allEditions
            .Select(e => new EditionOptionDto { Id = e.Id, AcademicYear = e.AcademicYear })
            .ToList();

        // Ustalenie domyślnej edycji (najnowsza po roku akademickim) lub wybranej przez użytkownika.
        EditionOptionDto? selectedEdition;
        if (editionId.HasValue)
        {
            selectedEdition = editionOptions.FirstOrDefault(e => e.Id == editionId.Value);
            if (selectedEdition is null)
            {
                return OperationResult<ScheduleViewDto>.NotFound(ScheduleErrorKeys.EDITION_NOT_FOUND);
            }
        }
        else
        {
            selectedEdition = editionOptions.FirstOrDefault();
        }

        if (selectedEdition is null)
        {
            return OperationResult<ScheduleViewDto>.Ok(new ScheduleViewDto
            {
                SelectedEdition = null,
                AvailableEditions = [],
                Slots = [],
                CanEditSchedule = strategy.CanEditSchedule,
                ShowTeamAndTopicColumns = strategy.ShowTeamAndTopicColumns
            });
        }

        var slots = await strategy.LoadSlotsAsync(selectedEdition.Id, user.UserId, _scheduleRepository);
        var slotDtos = slots.Select(MapToSlotDto).ToList();

        return OperationResult<ScheduleViewDto>.Ok(new ScheduleViewDto
        {
            SelectedEdition = selectedEdition,
            AvailableEditions = editionOptions,
            Slots = slotDtos,
            CanEditSchedule = strategy.CanEditSchedule,
            ShowTeamAndTopicColumns = strategy.ShowTeamAndTopicColumns
        });
    }

    private static PresentationSlotDto MapToSlotDto(PresentationSlot slot)
    {
        var juryNames = slot.JuryMembers
            .Select(jm => jm.CommissionMember.User)
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .Select(u => u.FirstName.Length > 0 ? $"{u.FirstName[0]}. {u.LastName}" : u.LastName)
            .ToList();

        return new PresentationSlotDto
        {
            Id = slot.Id,
            StartTime = slot.StartTime,
            EndTime = slot.EndTime,
            RoomDisplay = $"{slot.Room.Building}, {slot.Room.RoomNumber}",
            TeamName = slot.Team?.Name,
            ProjectTopic = slot.Team?.Project?.Topic,
            JuryMembers = juryNames
        };
    }
}
