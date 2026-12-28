using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.DTOs.Materials;
using ZpiConnect.BusinessLogic.Services.Interfaces;
using ZpiConnect.BusinessLogic.Services.Strategies;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Projects;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.BusinessLogic.Services;

/// <summary>
/// Serwis realizujący logikę biznesową przypadku użycia odczytu materiałów projektowych.
/// </summary>
public class MaterialsService : IMaterialsService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IProjectSummaryRepository _summaryRepository;
    private readonly IEnumerable<IMaterialDownloadStrategy> _downloadStrategies;

    /// <summary>
    /// Tworzy instancję serwisu materiałów projektowych z wymaganymi repozytoriami oraz strategiami pobierania.
    /// </summary>
    /// <param name="projectRepository">Repozytorium projektów i materiałów plikowych.</param>
    /// <param name="summaryRepository">Repozytorium fiszek projektowych.</param>
    /// <param name="downloadStrategies">Zarejestrowane strategie przygotowania materiałów do pobrania.</param>
    public MaterialsService(IProjectRepository projectRepository, IProjectSummaryRepository summaryRepository, IEnumerable<IMaterialDownloadStrategy> downloadStrategies)
    {
        _projectRepository = projectRepository;
        _summaryRepository = summaryRepository;
        _downloadStrategies = downloadStrategies;
    }

    /// <summary>
    /// Ustala ekran wejściowy modułu materiałów zależnie od roli zalogowanego użytkownika.
    /// </summary>
    /// <param name="currentUser">Kontekst zalogowanego użytkownika.</param>
    /// <returns>Identyfikator projektu do przekierowania studenta lub lista projektów dla opiekuna i komisji.</returns>
    public async Task<OperationResult<ProjectListSiteDto>> GetProjectsEntryAsync(UserContextDto currentUser)
    {
        if (!currentUser.CanAccessMaterials)
        {
            return OperationResult<ProjectListSiteDto>.Forbidden("No permission for read project materials");
        }

        // Członek zespołu należy do jednego projektu i pomija listę wyboru
        if (currentUser.IsTeamMember)
        {
            var studentProject = await _projectRepository.GetProjectForTeamMemberAsync(currentUser.UserId);
            if (studentProject is null)
            {
                return OperationResult<ProjectListSiteDto>.NotFound("Not found studenst project");
            }

            return OperationResult<ProjectListSiteDto>.Ok(new ProjectListSiteDto { RedirectToProjectId = studentProject.Id });
        }

        var activeEdition = await _projectRepository.GetActiveEditionAsync();
        if (activeEdition is null)
        {
            return OperationResult<ProjectListSiteDto>.Ok(new ProjectListSiteDto());
        }

        var projects = new List<Project>();

        if (currentUser.IsSupervisor)
        {
            var supervisedProjects = await _projectRepository.GetProjectsForSupervisorAsync(currentUser.UserId, activeEdition.Id);
            projects.AddRange(supervisedProjects);
        }

        if (currentUser.IsCommissionMemberOrChair)
        {
            var juryProjects = await _projectRepository.GetProjectsForCommissionMemberAsync(currentUser.UserId, activeEdition.Id);
            projects.AddRange(juryProjects);
        }

        var items = projects
            .DistinctBy(p => p.Id)
            .OrderBy(p => p.Team.Name)
            .Select(p => new ProjectListSiteItemDto { ProjectId = p.Id, Topic = p.Topic, TeamName = p.Team.Name, AcademicYear = p.Team.Edition.AcademicYear })
            .ToList();

        return OperationResult<ProjectListSiteDto>.Ok(new ProjectListSiteDto
        {
            ActiveEditionAcademicYear = activeEdition.AcademicYear,
            Projects = items
        });
    }

    /// <summary>
    /// Pobiera dane ekranu z trzema kartami materiałów projektu wraz z flagami uprawnień interfejsu.
    /// </summary>
    /// <param name="currentUser">Kontekst zalogowanego użytkownika.</param>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <returns>Zestawienie materiałów projektu lub status błędu.</returns>
    public async Task<OperationResult<ProjectMaterialsDto>> GetProjectMaterialsAsync(UserContextDto currentUser, int projectId)
    {
        var projectResult = await GetAuthorizedProjectAsync(currentUser, projectId);
        if (!projectResult.IsSuccess)
        {
            return MapError<ProjectMaterialsDto>(projectResult);
        }

        var project = projectResult.Data!;
        var summary = project.Materials.OfType<ProjectSummary>().FirstOrDefault();
        // plakat filtrujemy po MaterialType i pozniej rzutujemy bo ma typ ProjectFile, 
        // a prezentacja multimedialna dziedziczy tez po ProjectFile wiec nie mozna uzyc OfType bo mogloby tez zwrocic prezentacje
        var poster = project.Materials.FirstOrDefault(m => m.MaterialType == MaterialType.ProjectPoster) as ProjectFile;
        var presentation = project.Materials.OfType<MultimediaPresentation>().FirstOrDefault();

        var dto = new ProjectMaterialsDto
        {
            ProjectId = project.Id,
            ProjectTopic = project.Topic,
            TeamName = project.Team.Name,
            AcademicYear = project.Team.Edition.AcademicYear,
            CanEdit = currentUser.IsTeamMember,
            CanReturnToList = !currentUser.IsTeamMember,
            HasSummary = summary is not null,
            SummaryUploadedAt = summary?.UploadedAt,
            HasPoster = poster is not null,
            PosterFileName = poster?.FileName,
            PosterSizeMb = poster?.SizeMb,
            PosterUploadedAt = poster?.UploadedAt,
            HasPresentation = presentation is not null,
            PresentationFileName = presentation?.FileName,
            PresentationSizeMb = presentation?.SizeMb,
            PresentationUploadedAt = presentation?.UploadedAt,
            PresentationShareConsent = presentation?.ShareConsent
        };

        return OperationResult<ProjectMaterialsDto>.Ok(dto);
    }

    /// <summary>
    /// Pobiera szczegółową treść dwujęzycznej fiszki projektowej oraz przypisane do niej technologie.
    /// </summary>
    /// <param name="currentUser">Kontekst zalogowanego użytkownika.</param>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <returns>Dane podglądu fiszki projektowej lub status błędu.</returns>
    public async Task<OperationResult<ProjectSummaryViewDto>> GetProjectSummaryAsync(UserContextDto currentUser, int projectId)
    {
        var projectResult = await GetAuthorizedProjectAsync(currentUser, projectId);
        if (!projectResult.IsSuccess)
        {
            return MapError<ProjectSummaryViewDto>(projectResult);
        }

        var project = projectResult.Data!;
        var summary = await _summaryRepository.GetByProjectIdAsync(projectId, trackChanges: false);
        if (summary is null)
        {
            return OperationResult<ProjectSummaryViewDto>.NotFound("Project doesn't have summary yet");
        }

        var dto = new ProjectSummaryViewDto
        {
            ProjectId = project.Id,
            ProjectTopic = project.Topic,
            TeamName = project.Team.Name,
            AcademicYear = project.Team.Edition.AcademicYear,
            UploadedAt = summary.UploadedAt,
            AssumptionsPl = summary.Assumptions.Pl,
            AssumptionsEn = summary.Assumptions.En,
            ObjectivesPl = summary.Objectives.Pl,
            ObjectivesEn = summary.Objectives.En,
            ResultsPl = summary.Results.Pl,
            ResultsEn = summary.Results.En,
            Technologies = summary.SummaryTechnologies.Select(st => st.Technology.Name).OrderBy(name => name).ToList()
        };

        return OperationResult<ProjectSummaryViewDto>.Ok(dto);
    }

    /// <summary>
    /// Pobiera metadane plakatu projektowego lub prezentacji multimedialnej do ekranu podglądu.
    /// </summary>
    /// <param name="currentUser">Kontekst zalogowanego użytkownika.</param>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <param name="materialType">Rodzaj materiału plikowego (plakat lub prezentacja).</param>
    /// <returns>Metadane wybranego pliku lub status błędu.</returns>
    public async Task<OperationResult<ProjectFileViewDto>> GetProjectFileDetailsAsync(UserContextDto currentUser, int projectId, MaterialType materialType)
    {
        if (materialType == MaterialType.ProjectSummary)
        {
            return OperationResult<ProjectFileViewDto>.NotFound("ProjectSummary isn't type of project file");
        }

        var projectResult = await GetAuthorizedProjectAsync(currentUser, projectId);
        if (!projectResult.IsSuccess)
        {
            return MapError<ProjectFileViewDto>(projectResult);
        }

        var project = projectResult.Data!;
        var projectFile = await _projectRepository.GetFileMaterialAsync(projectId, materialType);
        if (projectFile is null)
        {
            return OperationResult<ProjectFileViewDto>.NotFound("No project material");
        }

        var dto = new ProjectFileViewDto
        {
            ProjectId = project.Id,
            ProjectTopic = project.Topic,
            MaterialType = projectFile.MaterialType,
            FileName = projectFile.FileName,
            SizeMb = projectFile.SizeMb,
            UploadedAt = projectFile.UploadedAt,
            Extension = projectFile.FileFormat?.Extension ?? Path.GetExtension(projectFile.FileName),
            ShareConsent = (projectFile as MultimediaPresentation)?.ShareConsent
        };

        return OperationResult<ProjectFileViewDto>.Ok(dto);
    }

    /// <summary>
    /// Weryfikuje dostęp do projektu i deleguje przygotowanie pliku do odpowiedniej strategii pobierania.
    /// </summary>
    /// <param name="currentUser">Kontekst zalogowanego użytkownika.</param>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <param name="materialType">Rodzaj materiału do pobrania.</param>
    /// <param name="contentRootPath">Ścieżka katalogu głównego aplikacji webowej.</param>
    /// <returns>Zawartość binarna pliku wraz z typem MIME i nazwą lub status błędu.</returns>
    public async Task<OperationResult<FileContentDto>> PrepareDownloadAsync(UserContextDto currentUser, int projectId, MaterialType materialType, string contentRootPath)
    {
        var projectResult = await GetAuthorizedProjectAsync(currentUser, projectId);
        if (!projectResult.IsSuccess)
        {
            return MapError<FileContentDto>(projectResult);
        }

        var strategy = _downloadStrategies.FirstOrDefault(s => s.CanHandle(materialType));
        if (strategy is null)
        {
            return OperationResult<FileContentDto>.NotFound("No download strategy for such material type");
        }

        return await strategy.PrepareDownloadAsync(projectId, materialType, contentRootPath);
    }

    /// <summary>
    /// Pobiera projekt i sprawdza, czy zalogowany użytkownik ma prawo dostępu do jego materiałów.
    /// </summary>
    /// <param name="currentUser">Kontekst zalogowanego użytkownika.</param>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <returns>Projekt w przypadku poprawnych uprawnień lub wynik błędu.</returns>
    private async Task<OperationResult<Project>> GetAuthorizedProjectAsync(UserContextDto currentUser, int projectId)
    {
        if (!currentUser.CanAccessMaterials)
        {
            return OperationResult<Project>.Forbidden("No permission for reading materials");
        }

        var project = await _projectRepository.GetProjectByIdWithMaterialsAsync(projectId);
        if (project is null)
        {
            return OperationResult<Project>.NotFound("Project not found");
        }

        if (!HasAccessToProject(project, currentUser))
        {
            return OperationResult<Project>.Forbidden("No permission for this project materials");
        }

        return OperationResult<Project>.Ok(project);
    }

    /// <summary>
    /// Weryfikuje reguły dostępu do konkretnego projektu na podstawie roli użytkownika.
    /// </summary>
    /// <param name="project">Projekt wraz z załadowanym zespołem, opiekunem, członkami i jurą.</param>
    /// <param name="currentUser">Kontekst zalogowanego użytkownika.</param>
    /// <returns>Wartość true, jeśli użytkownik może przeglądać materiały projektu.</returns>
    private static bool HasAccessToProject(Project project, UserContextDto currentUser)
    {
        if (currentUser.IsTeamMember)
        {
            return project.Team.Members.Any(m => m.UserRole.UserId == currentUser.UserId);
        }

        var isSupervisorOfTeam = currentUser.IsSupervisor
            && project.Team.Supervisor.UserId == currentUser.UserId;

        var isJuryOfTeam = currentUser.IsCommissionMemberOrChair
            && project.Team.PresentationSlot is not null
            && project.Team.PresentationSlot.JuryMembers.Any(jm => jm.CommissionMember.UserId == currentUser.UserId);

        return isSupervisorOfTeam || isJuryOfTeam;
    }

    /// <summary>
    /// Przepisuje nieudany wynik weryfikacji projektu na typ docelowy metody serwisu.
    /// </summary>
    /// <typeparam name="TTarget">Docelowy typ danych zwracany przez metodę serwisu.</typeparam>
    /// <param name="failedResult">Nieudany wynik pobierania projektu.</param>
    /// <returns>Wynik błędu o docelowym typie generycznym.</returns>
    private static OperationResult<TTarget> MapError<TTarget>(OperationResult<Project> failedResult)
    {
        switch (failedResult.Status)
        {
            case OperationStatus.Forbidden:
                return OperationResult<TTarget>.Forbidden(failedResult.ErrorMessage);

            case OperationStatus.NotFound:
                return OperationResult<TTarget>.NotFound(failedResult.ErrorMessage);

            default:
                return OperationResult<TTarget>.ValidationFailed(failedResult.ErrorMessage);
        }
    }
}