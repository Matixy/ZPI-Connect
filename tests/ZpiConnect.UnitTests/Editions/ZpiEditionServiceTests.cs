using Moq;
using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.DTOs.Editions;
using ZpiConnect.BusinessLogic.Services;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.UnitTests.Editions;

/// <summary>
/// Testy jednostkowe serwisu ZpiEditionService (przypadki typowe i brzegowe).
/// </summary>
public class ZpiEditionServiceTests
{
    private static readonly DateTimeOffset FixedNowUtc = new(2026, 12, 30, 12, 0, 0, TimeSpan.Zero);

    private readonly Mock<IZpiEditionRepository> _editionRepositoryMock = new();
    private readonly ZpiEditionService _service;

    public ZpiEditionServiceTests()
    {
        var timeProvider = new FixedTimeProvider(FixedNowUtc);
        _service = new ZpiEditionService(_editionRepositoryMock.Object, timeProvider);
    }

    [Fact]
    public async Task GetAllEditionsAsync_MarksEditionsEditableBasedOnGradesDeadlineBoundary()
    {
        // Arrange
        var editions = new List<ZpiEdition>
        {
            new()
            {
                Id = 3,
                AcademicYear = "2027/2028",
                MaterialsDeadline = FixedNowUtc.AddDays(100),
                GradesDeadline = FixedNowUtc.AddDays(114)
            },
            new()
            {
                Id = 2,
                AcademicYear = "2026/2027",
                MaterialsDeadline = FixedNowUtc.AddDays(-10),
                GradesDeadline = FixedNowUtc // przypadek brzegowy: dokładnie teraz
            },
            new()
            {
                Id = 1,
                AcademicYear = "2025/2026",
                MaterialsDeadline = FixedNowUtc.AddMonths(-6),
                GradesDeadline = FixedNowUtc.AddSeconds(-1) // tuż po terminie
            }
        };
        _editionRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(editions);

        // Act
        var result = await _service.GetAllEditionsAsync();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.True(result[0].IsEditable);
        Assert.True(result[1].IsEditable);
        Assert.False(result[2].IsEditable);
    }

    [Fact]
    public async Task GetEditionForEditAsync_WhenEditionDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        _editionRepositoryMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((ZpiEdition?)null);

        // Act
        var result = await _service.GetEditionForEditAsync(999);

        // Assert
        Assert.Equal(OperationStatus.NotFound, result.Status);
        Assert.Equal(EditionErrorKeys.NOT_FOUND, result.ErrorMessage);
    }

    [Fact]
    public async Task GetEditionForEditAsync_WhenEditionIsArchived_ReturnsForbidden()
    {
        // Arrange
        var archived = CreateEdition(1, "2025/2026", FixedNowUtc.AddMonths(-7), FixedNowUtc.AddMonths(-6));
        _editionRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(archived);

        // Act
        var result = await _service.GetEditionForEditAsync(1);

        // Assert
        Assert.Equal(OperationStatus.Forbidden, result.Status);
        Assert.Equal(EditionErrorKeys.ARCHIVED_READ_ONLY, result.ErrorMessage);
    }

    [Fact]
    public async Task GetEditionForEditAsync_WhenEditionIsEditable_ReturnsOk()
    {
        // Arrange
        var active = CreateEdition(2, "2026/2027", FixedNowUtc.AddDays(30), FixedNowUtc.AddDays(45));
        _editionRepositoryMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(active);

        // Act
        var result = await _service.GetEditionForEditAsync(2);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal("2026/2027", result.Data.AcademicYear);
        Assert.True(result.Data.IsEditable);
    }

    [Fact]
    public async Task CreateEditionAsync_WithValidData_ConvertsPolandSummerTimeToUtcAndSaves()
    {
        // Arrange
        ZpiEdition? captured = null;
        _editionRepositoryMock.Setup(r => r.ExistsByAcademicYearAsync("2027/2028")).ReturnsAsync(false);
        _editionRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<ZpiEdition>()))
            .Callback<ZpiEdition>(e => captured = e)
            .Returns(Task.CompletedTask);
        _editionRepositoryMock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var dto = new ZpiEditionCreateDto
        {
            AcademicYear = "  2027/2028  ",
            MaterialsDeadline = new DateTime(2028, 6, 4, 23, 59, 0), // CEST = UTC+2
            GradesDeadline = new DateTime(2028, 6, 18, 18, 0, 0)     // CEST = UTC+2
        };

        // Act
        var result = await _service.CreateEditionAsync(dto);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(captured);
        Assert.Equal("2027/2028", captured.AcademicYear);
        Assert.Equal(new DateTimeOffset(2028, 6, 4, 21, 59, 0, TimeSpan.Zero), captured.MaterialsDeadline);
        Assert.Equal(new DateTimeOffset(2028, 6, 18, 16, 0, 0, TimeSpan.Zero), captured.GradesDeadline);
        _editionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<ZpiEdition>()), Times.Once);
        _editionRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateEditionAsync_WithPastMaterialsDeadlineAndFutureGradesDeadline_Succeeds()
    {
        // Arrange
        _editionRepositoryMock.Setup(r => r.ExistsByAcademicYearAsync("2026/2027")).ReturnsAsync(false);

        var dto = new ZpiEditionCreateDto
        {
            AcademicYear = "2026/2027",
            MaterialsDeadline = new DateTime(2026, 11, 1, 12, 0, 0),
            GradesDeadline = new DateTime(2027, 1, 15, 18, 0, 0)
        };

        // Act
        var result = await _service.CreateEditionAsync(dto);

        // Assert
        Assert.True(result.IsSuccess);
        _editionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<ZpiEdition>()), Times.Once);
    }

    [Fact]
    public async Task CreateEditionAsync_WhenAllFieldsAreEmpty_ReturnsRequiredErrorsForAllFields()
    {
        // Arrange
        var dto = new ZpiEditionCreateDto
        {
            AcademicYear = "   ",
            MaterialsDeadline = null,
            GradesDeadline = null
        };

        // Act
        var result = await _service.CreateEditionAsync(dto);

        // Assert
        Assert.Equal(OperationStatus.ValidationFailed, result.Status);
        Assert.Equal(EditionErrorKeys.ACADEMIC_YEAR_REQUIRED, result.FieldErrors["AcademicYear"]);
        Assert.Equal(EditionErrorKeys.MATERIALS_DEADLINE_REQUIRED, result.FieldErrors["MaterialsDeadline"]);
        Assert.Equal(EditionErrorKeys.GRADES_DEADLINE_REQUIRED, result.FieldErrors["GradesDeadline"]);
        _editionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<ZpiEdition>()), Times.Never);
    }

    [Fact]
    public async Task CreateEditionAsync_WhenAcademicYearExceedsMaxLength_ReturnsTooLongError()
    {
        // Arrange
        var dto = new ZpiEditionCreateDto
        {
            AcademicYear = new string('1', 33),
            MaterialsDeadline = new DateTime(2028, 6, 4, 23, 59, 0),
            GradesDeadline = new DateTime(2028, 6, 18, 18, 0, 0)
        };

        // Act
        var result = await _service.CreateEditionAsync(dto);

        // Assert
        Assert.Equal(OperationStatus.ValidationFailed, result.Status);
        Assert.Equal(EditionErrorKeys.ACADEMIC_YEAR_TOO_LONG, result.FieldErrors["AcademicYear"]);
        _editionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<ZpiEdition>()), Times.Never);
    }

    [Theory]
    [InlineData("2026/2028")]
    [InlineData("2027/2026")]
    [InlineData("2026/2026")]
    [InlineData("2026")]
    [InlineData("26/27")]
    [InlineData("2026 / 2027")]
    [InlineData("abcd/efgh")]
    public async Task CreateEditionAsync_WhenAcademicYearFormatIsInvalid_ReturnsInvalidFormatError(string invalidYear)
    {
        // Arrange
        var dto = new ZpiEditionCreateDto
        {
            AcademicYear = invalidYear,
            MaterialsDeadline = new DateTime(2028, 6, 4, 23, 59, 0),
            GradesDeadline = new DateTime(2028, 6, 18, 18, 0, 0)
        };

        // Act
        var result = await _service.CreateEditionAsync(dto);

        // Assert
        Assert.Equal(OperationStatus.ValidationFailed, result.Status);
        Assert.Equal(EditionErrorKeys.ACADEMIC_YEAR_INVALID_FORMAT, result.FieldErrors["AcademicYear"]);
        _editionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<ZpiEdition>()), Times.Never);
    }

    [Fact]
    public async Task CreateEditionAsync_WhenAcademicYearAlreadyExists_ReturnsDuplicateError()
    {
        // Arrange
        _editionRepositoryMock.Setup(r => r.ExistsByAcademicYearAsync("2026/2027")).ReturnsAsync(true);
        var dto = new ZpiEditionCreateDto
        {
            AcademicYear = "2026/2027",
            MaterialsDeadline = new DateTime(2027, 6, 4, 23, 59, 0),
            GradesDeadline = new DateTime(2027, 6, 18, 18, 0, 0)
        };

        // Act
        var result = await _service.CreateEditionAsync(dto);

        // Assert
        Assert.Equal(OperationStatus.ValidationFailed, result.Status);
        Assert.Equal(EditionErrorKeys.ACADEMIC_YEAR_DUPLICATE, result.FieldErrors["AcademicYear"]);
        _editionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<ZpiEdition>()), Times.Never);
    }

    [Theory]
    [InlineData(2027, 6, 4, 23, 59)] // równe daty
    [InlineData(2027, 6, 4, 18, 0)]  // wcześniejsza data ocen
    public async Task CreateEditionAsync_WhenGradesDeadlineNotAfterMaterials_ReturnsValidationError(
        int year, int month, int day, int hour, int minute)
    {
        // Arrange
        _editionRepositoryMock.Setup(r => r.ExistsByAcademicYearAsync("2027/2028")).ReturnsAsync(false);
        var dto = new ZpiEditionCreateDto
        {
            AcademicYear = "2027/2028",
            MaterialsDeadline = new DateTime(2027, 6, 4, 23, 59, 0),
            GradesDeadline = new DateTime(year, month, day, hour, minute, 0)
        };

        // Act
        var result = await _service.CreateEditionAsync(dto);

        // Assert
        Assert.Equal(OperationStatus.ValidationFailed, result.Status);
        Assert.Equal(EditionErrorKeys.GRADES_MUST_BE_AFTER_MATERIALS, result.FieldErrors["GradesDeadline"]);
        _editionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<ZpiEdition>()), Times.Never);
    }

    [Fact]
    public async Task CreateEditionAsync_WhenDateFallsInDstGap_ReturnsInvalidDateFormatError()
    {
        // Arrange: 2027-03-28 02:30 nie istnieje w tej strefie czasowej przez zmiane czasu na letni
        _editionRepositoryMock.Setup(r => r.ExistsByAcademicYearAsync("2027/2028")).ReturnsAsync(false);
        var dto = new ZpiEditionCreateDto
        {
            AcademicYear = "2027/2028",
            MaterialsDeadline = new DateTime(2027, 3, 28, 2, 30, 0),
            GradesDeadline = new DateTime(2027, 6, 18, 18, 0, 0)
        };

        // Act
        var result = await _service.CreateEditionAsync(dto);

        // Assert
        Assert.Equal(OperationStatus.ValidationFailed, result.Status);
        Assert.Equal(EditionErrorKeys.INVALID_DATE_FORMAT, result.FieldErrors["MaterialsDeadline"]);
        _editionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<ZpiEdition>()), Times.Never);
    }

    [Fact]
    public async Task UpdateEditionAsync_WhenValid_UpdatesOnlyDeadlinesAndPreservesAcademicYear()
    {
        // Arrange
        var edition = CreateEdition(2, "2026/2027", FixedNowUtc.AddDays(30), FixedNowUtc.AddDays(45));
        _editionRepositoryMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(edition);

        var dto = new ZpiEditionUpdateDto
        {
            Id = 2,
            MaterialsDeadline = new DateTime(2027, 6, 10, 23, 59, 0), // CEST = UTC+2
            GradesDeadline = new DateTime(2027, 6, 25, 18, 0, 0)     // CEST = UTC+2
        };

        // Act
        var result = await _service.UpdateEditionAsync(dto);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("2026/2027", edition.AcademicYear);
        Assert.Equal(new DateTimeOffset(2027, 6, 10, 21, 59, 0, TimeSpan.Zero), edition.MaterialsDeadline);
        Assert.Equal(new DateTimeOffset(2027, 6, 25, 16, 0, 0, TimeSpan.Zero), edition.GradesDeadline);
        _editionRepositoryMock.Verify(r => r.Update(edition), Times.Once);
        _editionRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateEditionAsync_WhenEditionDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        _editionRepositoryMock.Setup(r => r.GetByIdAsync(42)).ReturnsAsync((ZpiEdition?)null);
        var dto = new ZpiEditionUpdateDto
        {
            Id = 42,
            MaterialsDeadline = new DateTime(2027, 6, 10, 23, 59, 0),
            GradesDeadline = new DateTime(2027, 6, 25, 18, 0, 0)
        };

        // Act
        var result = await _service.UpdateEditionAsync(dto);

        // Assert
        Assert.Equal(OperationStatus.NotFound, result.Status);
        Assert.Equal(EditionErrorKeys.NOT_FOUND, result.ErrorKey);
        _editionRepositoryMock.Verify(r => r.Update(It.IsAny<ZpiEdition>()), Times.Never);
    }

    [Fact]
    public async Task UpdateEditionAsync_WhenEditionIsArchived_ReturnsForbidden()
    {
        // Arrange
        var archived = CreateEdition(1, "2025/2026", FixedNowUtc.AddMonths(-7), FixedNowUtc.AddMonths(-6));
        _editionRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(archived);
        var dto = new ZpiEditionUpdateDto
        {
            Id = 1,
            MaterialsDeadline = new DateTime(2027, 6, 10, 23, 59, 0),
            GradesDeadline = new DateTime(2027, 6, 25, 18, 0, 0)
        };

        // Act
        var result = await _service.UpdateEditionAsync(dto);

        // Assert
        Assert.Equal(OperationStatus.Forbidden, result.Status);
        Assert.Equal(EditionErrorKeys.ARCHIVED_READ_ONLY, result.ErrorKey);
        _editionRepositoryMock.Verify(r => r.Update(It.IsAny<ZpiEdition>()), Times.Never);
    }

    [Fact]
    public async Task UpdateEditionAsync_WhenGradesDeadlineBeforeMaterials_ReturnsValidationErrorAndDoesNotSave()
    {
        // Arrange
        var edition = CreateEdition(2, "2026/2027", FixedNowUtc.AddDays(30), FixedNowUtc.AddDays(45));
        _editionRepositoryMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(edition);
        var dto = new ZpiEditionUpdateDto
        {
            Id = 2,
            MaterialsDeadline = new DateTime(2027, 6, 10, 23, 59, 0),
            GradesDeadline = new DateTime(2027, 6, 10, 18, 0, 0)
        };

        // Act
        var result = await _service.UpdateEditionAsync(dto);

        // Assert
        Assert.Equal(OperationStatus.ValidationFailed, result.Status);
        Assert.Equal(EditionErrorKeys.GRADES_MUST_BE_AFTER_MATERIALS, result.FieldErrors["GradesDeadline"]);
        _editionRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    private static ZpiEdition CreateEdition(
        int id,
        string academicYear,
        DateTimeOffset materialsDeadline,
        DateTimeOffset gradesDeadline) => new()
        {
            Id = id,
            AcademicYear = academicYear,
            MaterialsDeadline = materialsDeadline,
            GradesDeadline = gradesDeadline
        };

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
