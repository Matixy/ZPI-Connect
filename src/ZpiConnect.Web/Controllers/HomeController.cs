using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using ZpiConnect.BusinessLogic.Services.Interfaces;
using ZpiConnect.Web.Infrastructure;
using ZpiConnect.Web.Infrastructure.Navigation;
using ZpiConnect.Web.Models;

namespace ZpiConnect.Web.Controllers;

/// <summary>
/// Kontroler obsługujący wspólny Pulpit (MainMenu) dostosowany do roli użytkownika.
/// </summary>
[RequireMockLogin]
public class HomeController : Controller
{
    private static readonly TimeZoneInfo PolandTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Warsaw");
    private readonly IDashboardService _dashboardService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    /// <summary>
    /// Tworzy instancję kontrolera Pulpitu.
    /// </summary>
    /// <param name="dashboardService">Serwis dostarczający dane aktywnej edycji i najbliższego pokazu.</param>
    /// <param name="localizer">Lokalizator zasobów PL/EN.</param>
    public HomeController(IDashboardService dashboardService, IStringLocalizer<SharedResource> localizer)
    {
        _dashboardService = dashboardService;
        _localizer = localizer;
    }

    /// <summary>
    /// Wyświetla Pulpit z kartami modułów odpowiednimi dla roli aktywnego użytkownika.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var session = HttpContext.Session.GetUserSession()!;
        var summary = await _dashboardService.GetDashboardSummaryAsync(session.ToUserContext());

        string? formattedDeadline = null;
        if (summary.MaterialsDeadline.HasValue)
        {
            formattedDeadline = TimeZoneInfo.ConvertTime(summary.MaterialsDeadline.Value, PolandTimeZone)
                .ToString("dd.MM.yyyy");
        }

        string? nextPresentationText = null;
        if (summary.ShowNextPresentation)
        {
            if (summary.NextPresentationStartTime.HasValue && !string.IsNullOrWhiteSpace(summary.NextPresentationRoomDisplay))
            {
                var localStart = TimeZoneInfo.ConvertTime(summary.NextPresentationStartTime.Value, PolandTimeZone)
                    .ToString("dd.MM.yyyy, HH:mm");
                nextPresentationText = string.Format(
                    _localizer["Card_Schedule_NextPresentation"].Value,
                    localStart,
                    summary.NextPresentationRoomDisplay);
            }
            else
            {
                nextPresentationText = _localizer["Card_Schedule_NextPresentationNone"].Value;
            }
        }

        var cards = RoleNavigationProvider.GetDashboardCards(session.PrimaryRole)
            .Select(card => card.TitleKey == "Card_Schedule_Title" && nextPresentationText is not null
                ? card with { DynamicDescription = nextPresentationText }
                : card)
            .ToList();

        var viewModel = new DashboardViewModel
        {
            ActiveAcademicYear = summary.AcademicYear,
            FormattedMaterialsDeadline = formattedDeadline,
            Cards = cards
        };

        return View(viewModel);
    }
}
