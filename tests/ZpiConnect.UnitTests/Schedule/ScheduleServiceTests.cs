using Moq;
using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.DTOs.Schedule;
using ZpiConnect.BusinessLogic.Services;
using ZpiConnect.BusinessLogic.Services.Strategies;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Events;
using ZpiConnect.Domain.Entities.Projects;
using ZpiConnect.Domain.Entities.Users;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.UnitTests.Schedule;

/// <summary>
/// Testy jednostkowe serwisu ScheduleService oraz strategii dostępu dla poszczególnych ról.
/// </summary>
public class ScheduleServiceTests
{
    private readonly Mock<IZpiEditionRepository> _editionRepositoryMock = new();
    private readonly Mock<IScheduleRepository> _scheduleRepositoryMock = new();
    private readonly ScheduleService _service;

    public ScheduleServiceTests()
    {
        var strategies = new IScheduleAccessStrategy[]
        {
            new OrganizerScheduleStrategy(),
            new CommissionScheduleStrategy(),
            new TeamMemberScheduleStrategy()
        };

        _service = new ScheduleService(
            _editionRepositoryMock.Object,
            _scheduleRepositoryMock.Object,
            strategies);
    }

    [Fact]
    public async Task GetScheduleAsync_ForSupervisor_ReturnsForbiddenAndDoesNotQuerySlots()
    {
        // Arrange
        var user = new UserContextDto { UserId = 2, Roles = [RoleNames.SUPERVISOR] };

        // Act
        var result = await _service.GetScheduleAsync(user);

        // Assert
        Assert.Equal(OperationStatus.Forbidden, result.Status);
        Assert.Equal(ScheduleErrorKeys.ACCESS_DENIED, result.ErrorMessage);
        _scheduleRepositoryMock.Verify(r => r.GetSlotsForOrganizerAsync(It.IsAny<int>()), Times.Never);
        _scheduleRepositoryMock.Verify(r => r.GetSlotsForTeamMemberAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        _scheduleRepositoryMock.Verify(r => r.GetSlotsForCommissionMemberAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task GetScheduleAsync_WhenNoEditionsExist_ReturnsEmptyViewWithRoleFlags()
    {
        // Arrange
        var user = new UserContextDto { UserId = 1, Roles = [RoleNames.ZPI_ORGANIZER] };
        _editionRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync([]);

        // Act
        var result = await _service.GetScheduleAsync(user);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Null(result.Data.SelectedEdition);
        Assert.Empty(result.Data.AvailableEditions);
        Assert.Empty(result.Data.Slots);
        Assert.True(result.Data.CanEditSchedule);
        Assert.True(result.Data.ShowTeamAndTopicColumns);
    }

    [Fact]
    public async Task GetScheduleAsync_WhenRequestedEditionDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var user = new UserContextDto { UserId = 1, Roles = [RoleNames.ZPI_ORGANIZER] };
        _editionRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(CreateSampleEditions());

        // Act
        var result = await _service.GetScheduleAsync(user, editionId: 999);

        // Assert
        Assert.Equal(OperationStatus.NotFound, result.Status);
        Assert.Equal(ScheduleErrorKeys.EDITION_NOT_FOUND, result.ErrorMessage);
    }

    [Fact]
    public async Task GetScheduleAsync_ForOrganizer_UsesDefaultActiveEditionMapsJuryAndHandlesNullTeam()
    {
        // Arrange
        var user = new UserContextDto { UserId = 1, Roles = [RoleNames.ZPI_ORGANIZER] };
        _editionRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(CreateSampleEditions());

        var slotWithTeam = CreateSlot(
            id: 1,
            team: new ProjectTeam
            {
                Id = 1,
                Name = "Zespół ZPI-04",
                Project = new Project { Id = 1, TeamId = 1, Topic = "ZPI Connect" }
            },
            ("Anna", "Wiśniewska"),
            ("Kamil", "Nowak"),
            ("Adam", "Nowak"));

        var slotWithoutTeam = CreateSlot(id: 2, team: null);

        _scheduleRepositoryMock
            .Setup(r => r.GetSlotsForOrganizerAsync(2))
            .ReturnsAsync([slotWithTeam, slotWithoutTeam]);

        // Act
        var result = await _service.GetScheduleAsync(user);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(2, result.Data.SelectedEdition?.Id);
        Assert.Equal("2026/2027", result.Data.SelectedEdition?.AcademicYear);
        Assert.True(result.Data.CanEditSchedule);
        Assert.True(result.Data.ShowTeamAndTopicColumns);
        Assert.Equal(2, result.Data.Slots.Count);

        // Weryfikacja sortowania i formatowania jurorów: nazwisko, potem imię
        Assert.Equal(["A. Nowak", "K. Nowak", "A. Wiśniewska"], result.Data.Slots[0].JuryMembers);

        // Weryfikacja bezpiecznej obsługi slotu bez przypisanego zespołu
        Assert.Null(result.Data.Slots[1].TeamName);
        Assert.Null(result.Data.Slots[1].ProjectTopic);
    }

    [Fact]
    public async Task GetScheduleAsync_ForTeamMember_ReturnsThreeColumnsAndNoEditFlag()
    {
        // Arrange
        var user = new UserContextDto { UserId = 10, Roles = [RoleNames.TEAM_MEMBER] };
        _editionRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(CreateSampleEditions());
        _scheduleRepositoryMock
            .Setup(r => r.GetSlotsForTeamMemberAsync(2, 10))
            .ReturnsAsync([CreateSlot(id: 1, team: null, ("Adam", "Nowak"))]);

        // Act
        var result = await _service.GetScheduleAsync(user, editionId: 2);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.False(result.Data.CanEditSchedule);
        Assert.False(result.Data.ShowTeamAndTopicColumns);
        Assert.Single(result.Data.Slots);
        _scheduleRepositoryMock.Verify(r => r.GetSlotsForTeamMemberAsync(2, 10), Times.Once);
    }

    [Theory]
    [InlineData(RoleNames.COMMISSION_MEMBER)]
    [InlineData(RoleNames.COMMISSION_CHAIR)]
    public async Task GetScheduleAsync_ForCommissionRoles_ReturnsFiveColumnsAndNoEditFlag(string roleName)
    {
        // Arrange
        var user = new UserContextDto { UserId = 5, Roles = [roleName] };
        _editionRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(CreateSampleEditions());
        _scheduleRepositoryMock
            .Setup(r => r.GetSlotsForCommissionMemberAsync(2, 5))
            .ReturnsAsync([CreateSlot(id: 1, team: null, ("Kamil", "Nowak"))]);

        // Act
        var result = await _service.GetScheduleAsync(user, editionId: 2);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.False(result.Data.CanEditSchedule);
        Assert.True(result.Data.ShowTeamAndTopicColumns);
        Assert.Single(result.Data.Slots);
        _scheduleRepositoryMock.Verify(r => r.GetSlotsForCommissionMemberAsync(2, 5), Times.Once);
    }

    [Fact]
    public async Task GetScheduleAsync_WhenEditionHasNoSlots_ReturnsEmptySlotsList()
    {
        // Arrange
        var user = new UserContextDto { UserId = 1, Roles = [RoleNames.ZPI_ORGANIZER] };
        _editionRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(CreateSampleEditions());
        _scheduleRepositoryMock.Setup(r => r.GetSlotsForOrganizerAsync(1)).ReturnsAsync([]);

        // Act
        var result = await _service.GetScheduleAsync(user, editionId: 1);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal("2025/2026", result.Data.SelectedEdition?.AcademicYear);
        Assert.Empty(result.Data.Slots);
    }

    private static List<ZpiEdition> CreateSampleEditions() =>
    [
        new()
        {
            Id = 2,
            AcademicYear = "2026/2027",
            MaterialsDeadline = new DateTimeOffset(2027, 6, 4, 21, 59, 0, TimeSpan.Zero),
            GradesDeadline = new DateTimeOffset(2027, 6, 18, 16, 0, 0, TimeSpan.Zero)
        },
        new()
        {
            Id = 1,
            AcademicYear = "2025/2026",
            MaterialsDeadline = new DateTimeOffset(2026, 6, 5, 21, 59, 0, TimeSpan.Zero),
            GradesDeadline = new DateTimeOffset(2026, 6, 19, 16, 0, 0, TimeSpan.Zero)
        }
    ];

    private static PresentationSlot CreateSlot(
        int id,
        ProjectTeam? team,
        params (string FirstName, string LastName)[] jury)
    {
        var slot = new PresentationSlot
        {
            Id = id,
            ScheduleId = 1,
            RoomId = 1,
            Room = new PresentationRoom { Id = 1, Building = "C-13", RoomNumber = "S. 1.25" },
            TeamId = team?.Id,
            Team = team,
            StartTime = new DateTimeOffset(2027, 6, 15, 8, 0, 0, TimeSpan.Zero),
            EndTime = new DateTimeOffset(2027, 6, 15, 8, 20, 0, TimeSpan.Zero),
            JuryMembers = jury.Select((j, idx) => new PresentationSlotJuryMember
            {
                SlotId = id,
                CommissionMemberId = idx + 10,
                CommissionMember = new UserRole
                {
                    Id = idx + 10,
                    UserId = idx + 10,
                    RoleId = 3,
                    User = new User
                    {
                        Id = idx + 10,
                        FirstName = j.FirstName,
                        LastName = j.LastName,
                        Email = $"{j.FirstName.ToLowerInvariant()}.{j.LastName.ToLowerInvariant()}@pwr.edu.pl"
                    }
                }
            }).ToList()
        };

        return slot;
    }
}
