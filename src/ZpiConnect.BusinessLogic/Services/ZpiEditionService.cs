using System.Globalization;
using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.DTOs.Editions;
using ZpiConnect.BusinessLogic.Services.Interfaces;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.BusinessLogic.Services;

/// <summary>
/// Serwis realizujący logikę biznesową przpadku użycia CRU edycja ZPI.
/// </summary>
public class ZpiEditionService : IZpiEditionService
{
    private const int MaxAcademicYearLength = 32;

    private static readonly TimeZoneInfo PolandTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Warsaw");

    /// <summary>
    /// Akceptowalne formaty dat zapewniające integralność niezależnie od regionu / kultury przeglądarki.
    /// </summary>
    private static readonly string[] AcceptedDateFormats =
    [
        "yyyy-MM-dd HH:mm",
        "yyyy-MM-dd H:mm",
        "yyyy-MM-ddTHH:mm",
        "yyyy-MM-dd HH:mm:ss",
        "yyyy-MM-ddTHH:mm:ss",
        "dd.MM.yyyy HH:mm",
        "dd.MM.yyyy H:mm",
        "dd-MM-yyyy HH:mm",
        "dd/MM/yyyy HH:mm"
    ];

    private readonly IZpiEditionRepository _editionRepository;
    private readonly TimeProvider _timeProvider;

    /// <summary>
    /// Konstruktor który tworzy instancję serwisu edycji ZPI.
    /// </summary>
    /// <param name="editionRepository">Repozytorium edycji ZPI.</param>
    /// <param name="timeProvider">Dostawca bieżącego czasu UTC (ułatwiający testy jednostkowe)</param>
    public ZpiEditionService(IZpiEditionRepository editionRepository, TimeProvider timeProvider)
    {
        _editionRepository = editionRepository;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<List<ZpiEditionViewDto>> GetAllEditionsAsync()
    {
        var editions = await _editionRepository.GetAllAsync();
        var nowUtc = _timeProvider.GetUtcNow();

        return editions.Select(e => MapToViewDto(e, nowUtc)).ToList();
    }

    /// <inheritdoc />
    public async Task<OperationResult<ZpiEditionViewDto>> GetEditionForEditAsync(int id)
    {
        var edition = await _editionRepository.GetByIdAsync(id);

        // brak edycji zpi do edycji
        if (edition is null)
        {
            return OperationResult<ZpiEditionViewDto>.NotFound(EditionErrorKeys.NOT_FOUND);
        }

        var nowUtc = _timeProvider.GetUtcNow();

        // edycja archiwalna
        if (!IsEditable(edition, nowUtc))
        {
            return OperationResult<ZpiEditionViewDto>.Forbidden(EditionErrorKeys.ARCHIVED_READ_ONLY);
        }

        return OperationResult<ZpiEditionViewDto>.Ok(MapToViewDto(edition, nowUtc));
    }

    /// <inheritdoc />
    public async Task<ZpiEditionSaveResult> CreateEditionAsync(ZpiEditionCreateDto dto)
    {
        var fieldErrors = new Dictionary<string, string>();
        var academicYear = dto.AcademicYear?.Trim() ?? string.Empty;

        // walidacja roku akademickiego
        if (string.IsNullOrWhiteSpace(academicYear))
        {
            fieldErrors[nameof(dto.AcademicYear)] = EditionErrorKeys.ACADEMIC_YEAR_REQUIRED;
        }
        else if (academicYear.Length > MaxAcademicYearLength)
        {
            fieldErrors[nameof(dto.AcademicYear)] = EditionErrorKeys.ACADEMIC_YEAR_TOO_LONG;
        }
        else if (await _editionRepository.ExistsByAcademicYearAsync(academicYear))
        {
            fieldErrors[nameof(dto.AcademicYear)] = EditionErrorKeys.ACADEMIC_YEAR_DUPLICATE;
        }

        // walidacja terminow granicznych
        var (materialsUtc, gradesUtc) = ValidateDeadlines(
            dto.MaterialsDeadline,
            dto.GradesDeadline,
            fieldErrors);

        // wykryto bledy
        if (fieldErrors.Count > 0)
        {
            return ZpiEditionSaveResult.ValidationFailed(fieldErrors); // zwrocenie obiektu niepowodzenia
        }

        var edition = new ZpiEdition // stworzenie nowej edycji zpi
        {
            AcademicYear = academicYear,
            MaterialsDeadline = materialsUtc!.Value,
            GradesDeadline = gradesUtc!.Value,
        };

        // dodanie edycji zpi
        await _editionRepository.AddAsync(edition);
        await _editionRepository.SaveChangesAsync();

        var nowUtc = _timeProvider.GetUtcNow();
        return ZpiEditionSaveResult.Ok(MapToViewDto(edition, nowUtc)); // zwrocenie obiektu powodzenia operacji
    }

    /// <inheritdoc />
    public async Task<ZpiEditionSaveResult> UpdateEditionAsync(ZpiEditionUpdateDto dto)
    {
        var edition = await _editionRepository.GetByIdAsync(dto.Id);

        // brak wyszukiwaniej edycji
        if (edition is null)
        {
            return ZpiEditionSaveResult.NotFound(EditionErrorKeys.NOT_FOUND);
        }

        var nowUtc = _timeProvider.GetUtcNow();

        // edycja archiwalna- nie mozna jej edytowac
        if (!IsEditable(edition, nowUtc))
        {
            return ZpiEditionSaveResult.Forbidden(EditionErrorKeys.ARCHIVED_READ_ONLY);
        }

        // walidacja terminow granicznych
        var fieldErrors = new Dictionary<string, string>();
        var (materialsUtc, gradesUtc) = ValidateDeadlines(
            dto.MaterialsDeadline,
            dto.GradesDeadline,
            fieldErrors);

        // wykryto bledy podczas walidacji
        if (fieldErrors.Count > 0)
        {
            return ZpiEditionSaveResult.ValidationFailed(fieldErrors); // zwrocenie obiektu niepowodzenia operacji
        }

        //
        edition.MaterialsDeadline = materialsUtc!.Value;
        edition.GradesDeadline = gradesUtc!.Value;

        // zapisanie zmian w bazie danych
        _editionRepository.Update(edition);
        await _editionRepository.SaveChangesAsync();

        return ZpiEditionSaveResult.Ok(MapToViewDto(edition, nowUtc));
    }

    // prywatne metody pomocnicze

    private static (DateTimeOffset? MaterialsUtc, DateTimeOffset? GradesUtc) ValidateDeadlines(
        string? materialsInput,
        string? gradesInput,
        Dictionary<string, string> fieldErrors)
    {
        DateTimeOffset? materialsUtc = null;
        DateTimeOffset? gradesUtc = null;

        // walidacja terminu granicznego materialow projektowych
        if (string.IsNullOrWhiteSpace(materialsInput))
        {
            fieldErrors[nameof(ZpiEditionUpdateDto.MaterialsDeadline)] = EditionErrorKeys.MATERIALS_DEADLINE_REQUIRED;
        }
        else if (TryParsePolandDateTimeToUtc(materialsInput, out var parsedMaterials))
        {
            materialsUtc = parsedMaterials;
        }
        else
        {
            fieldErrors[nameof(ZpiEditionUpdateDto.MaterialsDeadline)] = EditionErrorKeys.INVALID_DATE_FORMAT;
        }

        // walidacja terminu granicznego ocen
        if (string.IsNullOrWhiteSpace(gradesInput))
        {
            fieldErrors[nameof(ZpiEditionUpdateDto.GradesDeadline)] = EditionErrorKeys.GRADES_DEADLINE_REQUIRED;
        }
        else if (TryParsePolandDateTimeToUtc(gradesInput, out var parsedGrades))
        {
            gradesUtc = parsedGrades;
        }
        else
        {
            fieldErrors[nameof(ZpiEditionUpdateDto.GradesDeadline)] = EditionErrorKeys.INVALID_DATE_FORMAT;
        }

        // Reguła biznesowa z diagramu terminGranicznyOcen > terminGranicznyMaterialow
        if (materialsUtc.HasValue && gradesUtc.HasValue && gradesUtc.Value <= materialsUtc.Value)
        {
            fieldErrors[nameof(ZpiEditionUpdateDto.GradesDeadline)] = EditionErrorKeys.GRADES_MUST_BE_AFTER_MATERIALS;
        }

        return (materialsUtc, gradesUtc);
    }

    private static bool TryParsePolandDateTimeToUtc(string input, out DateTimeOffset utcResult)
    {
        utcResult = default;
        var trimmed = input.Trim();

        if (!DateTime.TryParseExact(
                trimmed,
                AcceptedDateFormats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var localDateTime))
        {
            return false;
        }

        var unspecified = DateTime.SpecifyKind(localDateTime, DateTimeKind.Unspecified);
        if (PolandTimeZone.IsInvalidTime(unspecified))
        {
            return false;
        }

        var offset = PolandTimeZone.GetUtcOffset(unspecified);
        utcResult = new DateTimeOffset(unspecified, offset).ToUniversalTime();
        return true;
    }

    private static bool IsEditable(ZpiEdition edition, DateTimeOffset nowUtc)
    {
        return edition.GradesDeadline >= nowUtc;
    }

    private static ZpiEditionViewDto MapToViewDto(ZpiEdition edition, DateTimeOffset nowUtc) => new()
    {
        Id = edition.Id,
        AcademicYear = edition.AcademicYear,
        MaterialsDeadline = edition.MaterialsDeadline,
        GradesDeadline = edition.GradesDeadline,
        IsEditable = IsEditable(edition, nowUtc)
    };
}
