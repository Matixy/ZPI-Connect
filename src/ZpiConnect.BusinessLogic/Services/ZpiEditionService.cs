using System.Globalization;
using System.Text.RegularExpressions;
using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.DTOs.Editions;
using ZpiConnect.BusinessLogic.Services.Interfaces;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.BusinessLogic.Services;

/// <summary>
/// Implementacja logiki biznesowej dla przypadku użycia CRU edycja ZPI.
/// </summary>
public partial class ZpiEditionService : IZpiEditionService
{
    private const int MaxAcademicYearLength = 32;
    private static readonly TimeZoneInfo PolandTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Warsaw");

    private readonly IZpiEditionRepository _editionRepository;
    private readonly TimeProvider _timeProvider;

    /// <summary>
    /// Tworzy instancję serwisu edycji ZPI.
    /// </summary>
    /// <param name="editionRepository">Repozytorium edycji ZPI.</param>
    /// <param name="timeProvider">Dostawca bieżącego czasu UTC.</param>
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
        if (edition is null)
        {
            return OperationResult<ZpiEditionViewDto>.NotFound(EditionErrorKeys.NOT_FOUND);
        }

        var nowUtc = _timeProvider.GetUtcNow();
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

        // 1. Walidacja formatu RRRR/(RRRR+1), długości i unikalności roku akademickiego
        if (string.IsNullOrWhiteSpace(academicYear))
        {
            fieldErrors[nameof(dto.AcademicYear)] = EditionErrorKeys.ACADEMIC_YEAR_REQUIRED;
        }
        else if (academicYear.Length > MaxAcademicYearLength)
        {
            fieldErrors[nameof(dto.AcademicYear)] = EditionErrorKeys.ACADEMIC_YEAR_TOO_LONG;
        }
        else if (!IsValidAcademicYear(academicYear))
        {
            fieldErrors[nameof(dto.AcademicYear)] = EditionErrorKeys.ACADEMIC_YEAR_INVALID_FORMAT;
        }
        else if (await _editionRepository.ExistsByAcademicYearAsync(academicYear))
        {
            fieldErrors[nameof(dto.AcademicYear)] = EditionErrorKeys.ACADEMIC_YEAR_DUPLICATE;
        }

        // 2. Walidacja obu terminów granicznych
        var (materialsUtc, gradesUtc) = ValidateDeadlines(
            dto.MaterialsDeadline,
            dto.GradesDeadline,
            fieldErrors);

        if (fieldErrors.Count > 0)
        {
            return ZpiEditionSaveResult.ValidationFailed(fieldErrors);
        }

        var edition = new ZpiEdition
        {
            AcademicYear = academicYear,
            MaterialsDeadline = materialsUtc!.Value,
            GradesDeadline = gradesUtc!.Value
        };

        await _editionRepository.AddAsync(edition);
        await _editionRepository.SaveChangesAsync();

        var nowUtc = _timeProvider.GetUtcNow();
        return ZpiEditionSaveResult.Ok(MapToViewDto(edition, nowUtc));
    }

    /// <inheritdoc />
    public async Task<ZpiEditionSaveResult> UpdateEditionAsync(ZpiEditionUpdateDto dto)
    {
        var edition = await _editionRepository.GetByIdAsync(dto.Id);
        if (edition is null)
        {
            return ZpiEditionSaveResult.NotFound(EditionErrorKeys.NOT_FOUND);
        }

        var nowUtc = _timeProvider.GetUtcNow();
        if (!IsEditable(edition, nowUtc))
        {
            return ZpiEditionSaveResult.Forbidden(EditionErrorKeys.ARCHIVED_READ_ONLY);
        }

        var fieldErrors = new Dictionary<string, string>();
        var (materialsUtc, gradesUtc) = ValidateDeadlines(
            dto.MaterialsDeadline,
            dto.GradesDeadline,
            fieldErrors);

        if (fieldErrors.Count > 0)
        {
            return ZpiEditionSaveResult.ValidationFailed(fieldErrors);
        }

        edition.MaterialsDeadline = materialsUtc!.Value;
        edition.GradesDeadline = gradesUtc!.Value;

        _editionRepository.Update(edition);
        await _editionRepository.SaveChangesAsync();

        return ZpiEditionSaveResult.Ok(MapToViewDto(edition, nowUtc));
    }

    private static bool IsValidAcademicYear(string academicYear)
    {
        var match = AcademicYearRegex().Match(academicYear);
        if (!match.Success)
        {
            return false;
        }

        var startYear = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        var endYear = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
        return endYear == startYear + 1;
    }

    [GeneratedRegex(@"^(\d{4})/(\d{4})$")]
    private static partial Regex AcademicYearRegex();

    private static (DateTimeOffset? MaterialsUtc, DateTimeOffset? GradesUtc) ValidateDeadlines(
        DateTime? materialsLocal,
        DateTime? gradesLocal,
        Dictionary<string, string> fieldErrors)
    {
        DateTimeOffset? materialsUtc = null;
        DateTimeOffset? gradesUtc = null;

        if (!materialsLocal.HasValue)
        {
            fieldErrors[nameof(ZpiEditionUpdateDto.MaterialsDeadline)] = EditionErrorKeys.MATERIALS_DEADLINE_REQUIRED;
        }
        else if (TryConvertPolandLocalToUtc(materialsLocal.Value, out var parsedMaterials))
        {
            materialsUtc = parsedMaterials;
        }
        else
        {
            fieldErrors[nameof(ZpiEditionUpdateDto.MaterialsDeadline)] = EditionErrorKeys.INVALID_DATE_FORMAT;
        }

        if (!gradesLocal.HasValue)
        {
            fieldErrors[nameof(ZpiEditionUpdateDto.GradesDeadline)] = EditionErrorKeys.GRADES_DEADLINE_REQUIRED;
        }
        else if (TryConvertPolandLocalToUtc(gradesLocal.Value, out var parsedGrades))
        {
            gradesUtc = parsedGrades;
        }
        else
        {
            fieldErrors[nameof(ZpiEditionUpdateDto.GradesDeadline)] = EditionErrorKeys.INVALID_DATE_FORMAT;
        }

        if (materialsUtc.HasValue && gradesUtc.HasValue && gradesUtc.Value <= materialsUtc.Value)
        {
            fieldErrors[nameof(ZpiEditionUpdateDto.GradesDeadline)] = EditionErrorKeys.GRADES_MUST_BE_AFTER_MATERIALS;
        }

        return (materialsUtc, gradesUtc);
    }

    private static bool TryConvertPolandLocalToUtc(DateTime localDateTime, out DateTimeOffset utcResult)
    {
        utcResult = default;
        var unspecified = DateTime.SpecifyKind(localDateTime, DateTimeKind.Unspecified);

        if (PolandTimeZone.IsInvalidTime(unspecified))
        {
            return false;
        }

        var offset = PolandTimeZone.GetUtcOffset(unspecified);
        utcResult = new DateTimeOffset(unspecified, offset).ToUniversalTime();
        return true;
    }

    private static bool IsEditable(ZpiEdition edition, DateTimeOffset nowUtc) =>
        edition.GradesDeadline >= nowUtc;

    private static ZpiEditionViewDto MapToViewDto(ZpiEdition edition, DateTimeOffset nowUtc) => new()
    {
        Id = edition.Id,
        AcademicYear = edition.AcademicYear,
        MaterialsDeadline = edition.MaterialsDeadline,
        GradesDeadline = edition.GradesDeadline,
        IsEditable = IsEditable(edition, nowUtc)
    };
}
