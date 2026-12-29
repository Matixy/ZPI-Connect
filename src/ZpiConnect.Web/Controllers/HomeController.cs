using Microsoft.AspNetCore.Mvc;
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

    /// <summary>
    /// Tworzy instancję kontrolera Pulpitu.
    /// </summary>
    /// <param name="dashboardService">Serwis dostarczający dane aktywnej edycji ZPI.</param>
    public HomeController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    /// <summary>
    /// Wyświetla Pulpit z kartami modułów odpowiednimi dla roli aktywnego użytkownika.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var session = HttpContext.Session.GetUserSession()!;
        var activeEdition = await _dashboardService.GetActiveEditionSummaryAsync();

        string? formattedDeadline = null;
        if (activeEdition is not null)
        {
            var localDeadline = TimeZoneInfo.ConvertTime(activeEdition.MaterialsDeadline, PolandTimeZone);
            formattedDeadline = localDeadline.ToString("dd.MM.yyyy");
        }

        var viewModel = new DashboardViewModel
        {
            ActiveAcademicYear = activeEdition?.AcademicYear,
            FormattedMaterialsDeadline = formattedDeadline,
            Cards = RoleNavigationProvider.GetDashboardCards(session.PrimaryRole)
        };

        return View(viewModel);
    }
}
