using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.DTOs.Schedule;
using ZpiConnect.BusinessLogic.Services.Interfaces;
using ZpiConnect.Domain.Enums;
using ZpiConnect.Web.Infrastructure;
using ZpiConnect.Web.Models.Schedule;

namespace ZpiConnect.Web.Controllers;

/// <summary>
/// Kontroler obsługujący przypadek użycia R odczyt harmonogramu.
/// Rola CommissionChair przechodzi filtr dla CommissionMember.
/// </summary>
[RequireMockLogin(RoleNames.ZPI_ORGANIZER, RoleNames.TEAM_MEMBER, RoleNames.COMMISSION_MEMBER)]
public class ScheduleController : Controller
{
    private static readonly TimeZoneInfo PolandTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Warsaw");

    private readonly IScheduleService _scheduleService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    /// <summary>
    /// Tworzy instancję kontrolera harmonogramu.
    /// </summary>
    /// <param name="scheduleService">Serwis logiki biznesowej harmonogramu.</param>
    /// <param name="localizer">Lokalizator zasobów PL/EN.</param>
    public ScheduleController(IScheduleService scheduleService, IStringLocalizer<SharedResource> localizer)
    {
        _scheduleService = scheduleService;
        _localizer = localizer;
    }

    /// <summary>
    /// Wyświetla harmonogram wydarzenia dla wybranej (lub domyślnej aktywnej) edycji ZPI.
    /// </summary>
    /// <param name="editionId">Opcjonalny identyfikator edycji ZPI.</param>
    /// <param name="selectEdition">Wartość true otwiera modal zmiany wyświetlanej edycji.</param>
    [HttpGet]
    public async Task<IActionResult> Index(int? editionId = null, bool selectEdition = false)
    {
        var userContext = HttpContext.Session.GetUserSession()!.ToUserContext();
        var result = await _scheduleService.GetScheduleAsync(userContext, editionId);

        if (result.Status == OperationStatus.Forbidden)
        {
            return Forbid();
        }

        if (result.Status == OperationStatus.NotFound || result.Data is null)
        {
            var errorKey = result.ErrorMessage ?? ScheduleErrorKeys.EDITION_NOT_FOUND;
            TempData["SnackbarError"] = _localizer[errorKey].Value;
            return RedirectToAction(nameof(Index));
        }

        var data = result.Data;
        var rows = data.Slots.Select(s => new ScheduleSlotRowViewModel
        {
            Id = s.Id,
            StartTime = ToPolandLocal(s.StartTime),
            EndTime = ToPolandLocal(s.EndTime),
            RoomDisplay = s.RoomDisplay,
            TeamName = s.TeamName,
            ProjectTopic = s.ProjectTopic,
            JuryMembers = s.JuryMembers
        }).ToList();

        var modal = selectEdition && data.AvailableEditions.Count > 0
            ? new SelectEditionModalViewModel
            {
                SelectedEditionId = data.SelectedEdition?.Id,
                AvailableEditions = data.AvailableEditions
            }
            : null;

        var viewModel = new ScheduleIndexViewModel
        {
            SelectedEdition = data.SelectedEdition,
            Slots = rows,
            CanEditSchedule = data.CanEditSchedule,
            ShowTeamAndTopicColumns = data.ShowTeamAndTopicColumns,
            HasEditions = data.AvailableEditions.Count > 0,
            SelectEditionModal = modal
        };

        return View(viewModel);
    }

    private static DateTimeOffset ToPolandLocal(DateTimeOffset utcValue) =>
        TimeZoneInfo.ConvertTime(utcValue, PolandTimeZone);
}
