using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.DTOs.Editions;
using ZpiConnect.BusinessLogic.Services.Interfaces;
using ZpiConnect.Domain.Enums;
using ZpiConnect.Web.Infrastructure;
using ZpiConnect.Web.Models.Editions;

namespace ZpiConnect.Web.Controllers;

/// <summary>
/// Kontroler obsługujący przypadek użycia CRU edycja ZPI (wyłącznie dla roli Organizator ZPI).
/// </summary>
[RequireMockLogin(RoleNames.ZPI_ORGANIZER)]
public class EditionsController : Controller
{
    private static readonly TimeZoneInfo PolandTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Warsaw");

    private readonly IZpiEditionService _editionService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    /// <summary>
    /// Tworzy instancję kontrolera zarządzania edycjami ZPI.
    /// </summary>
    /// <param name="editionService">Serwis logiki biznesowej dla edycji ZPI.</param>
    /// <param name="localizer">Lokalizator zasobów PL/EN.</param>
    public EditionsController(IZpiEditionService editionService, IStringLocalizer<SharedResource> localizer)
    {
        _editionService = editionService;
        _localizer = localizer;
    }

    /// <summary>
    /// Wyświetla listę edycji ZPI oraz opcjonalnie otwiera modal dodawania lub edycji.
    /// </summary>
    /// <param name="modal">Wartość "create" otwiera modal tworzenia nowej edycji.</param>
    /// <param name="editId">Identyfikator edycji do otwarcia w modalu edycji.</param>
    [HttpGet]
    public async Task<IActionResult> Index(string? modal = null, int? editId = null)
    {
        EditionFormModalViewModel? activeModal = null;

        if (string.Equals(modal, "create", StringComparison.OrdinalIgnoreCase))
        {
            activeModal = new EditionFormModalViewModel { IsEditMode = false };
        }
        else if (editId.HasValue)
        {
            var editResult = await _editionService.GetEditionForEditAsync(editId.Value);
            if (!editResult.IsSuccess || editResult.Data is null)
            {
                var errorKey = editResult.ErrorMessage ?? EditionErrorKeys.NOT_FOUND;
                TempData["SnackbarError"] = _localizer[errorKey].Value;
                return RedirectToAction(nameof(Index));
            }

            activeModal = new EditionFormModalViewModel
            {
                IsEditMode = true,
                Id = editResult.Data.Id,
                AcademicYear = editResult.Data.AcademicYear,
                MaterialsDeadline = ToPolandLocal(editResult.Data.MaterialsDeadline).DateTime,
                GradesDeadline = ToPolandLocal(editResult.Data.GradesDeadline).DateTime
            };
        }

        var viewModel = await BuildIndexViewModelAsync(activeModal);
        return View(viewModel);
    }

    /// <summary>
    /// Przetwarza formularz tworzenia nowej edycji ZPI (PRG przy sukcesie, ponowne otwarcie modala przy błędach).
    /// </summary>
    /// <param name="dto">Dane nowej edycji z formularza.</param>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ZpiEditionCreateDto dto)
    {
        var result = await _editionService.CreateEditionAsync(dto);
        if (result.IsSuccess && result.Data is not null)
        {
            TempData["SnackbarMessage"] = string.Format(
                _localizer["Editions_SavedSuccess"].Value,
                result.Data.AcademicYear);
            return RedirectToAction(nameof(Index));
        }

        var modal = new EditionFormModalViewModel
        {
            IsEditMode = false,
            AcademicYear = dto.AcademicYear ?? string.Empty,
            MaterialsDeadline = dto.MaterialsDeadline,
            GradesDeadline = dto.GradesDeadline,
            FieldErrors = MergeAndLocalizeFieldErrors(result.FieldErrors)
        };

        var viewModel = await BuildIndexViewModelAsync(modal);
        return View(nameof(Index), viewModel);
    }

    /// <summary>
    /// Przetwarza formularz edycji terminów granicznych istniejącej edycji ZPI.
    /// </summary>
    /// <param name="dto">Nowe terminy graniczne dla edycji.</param>
    /// <param name="academicYearDisplay">Rok akademicki wyświetlany w tytule modala przy ponownym renderowaniu błędów.</param>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ZpiEditionUpdateDto dto, string? academicYearDisplay = null)
    {
        var result = await _editionService.UpdateEditionAsync(dto);
        if (result.IsSuccess && result.Data is not null)
        {
            TempData["SnackbarMessage"] = string.Format(
                _localizer["Editions_SavedSuccess"].Value,
                result.Data.AcademicYear);
            return RedirectToAction(nameof(Index));
        }

        if (result.Status is OperationStatus.NotFound or OperationStatus.Forbidden)
        {
            var errorKey = result.ErrorKey ?? EditionErrorKeys.NOT_FOUND;
            TempData["SnackbarError"] = _localizer[errorKey].Value;
            return RedirectToAction(nameof(Index));
        }

        var modal = new EditionFormModalViewModel
        {
            IsEditMode = true,
            Id = dto.Id,
            AcademicYear = academicYearDisplay ?? string.Empty,
            MaterialsDeadline = dto.MaterialsDeadline,
            GradesDeadline = dto.GradesDeadline,
            FieldErrors = MergeAndLocalizeFieldErrors(result.FieldErrors)
        };

        var viewModel = await BuildIndexViewModelAsync(modal);
        return View(nameof(Index), viewModel);
    }

    private async Task<EditionsIndexViewModel> BuildIndexViewModelAsync(EditionFormModalViewModel? activeModal)
    {
        var editions = await _editionService.GetAllEditionsAsync();

        var rows = editions.Select(e => new EditionRowViewModel
        {
            Id = e.Id,
            AcademicYear = e.AcademicYear,
            MaterialsDeadline = ToPolandLocal(e.MaterialsDeadline),
            GradesDeadline = ToPolandLocal(e.GradesDeadline),
            IsEditable = e.IsEditable
        }).ToList();

        return new EditionsIndexViewModel
        {
            Editions = rows,
            ActiveModal = activeModal
        };
    }

    private Dictionary<string, string> MergeAndLocalizeFieldErrors(IReadOnlyDictionary<string, string> fieldErrors)
    {
        var localized = fieldErrors.ToDictionary(pair => pair.Key, pair => _localizer[pair.Value].Value);

        // Jeśli ktos wyslal niepoprawny tekst recznie
        foreach (var field in new[] { nameof(ZpiEditionUpdateDto.MaterialsDeadline), nameof(ZpiEditionUpdateDto.GradesDeadline) })
        {
            if (ModelState.TryGetValue(field, out var entry) && entry.Errors.Count > 0)
            {
                localized[field] = _localizer[EditionErrorKeys.INVALID_DATE_FORMAT].Value;
            }
        }

        return localized;
    }

    private static DateTimeOffset ToPolandLocal(DateTimeOffset utcValue) =>
        TimeZoneInfo.ConvertTime(utcValue, PolandTimeZone);
}
