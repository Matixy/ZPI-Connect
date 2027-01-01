using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.DTOs.Materials;
using ZpiConnect.BusinessLogic.Services.Interfaces;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Entities.Projects;
using ZpiConnect.Domain.Enums;
using ZpiConnect.Domain.ValueObjects;

namespace ZpiConnect.BusinessLogic.Services;

/// <summary>
/// Serwis realizujący logikę biznesową tworzenia i edycji dwujęzycznej fiszki projektowej.
/// </summary>
public class ProjectSummaryService : IProjectSummaryService
{
    private const int MAX_TECHNOLOGY_NAME_LENGTH = 100;

    private readonly IProjectRepository _projectRepository;
    private readonly IProjectSummaryRepository _summaryRepository;
    private readonly TimeProvider _timeProvider;

    /// <summary>
    /// Tworzy instancję serwisu fiszki projektowej.
    /// </summary>
    /// <param name="projectRepository">Repozytorium projektów służące do weryfikacji zespołu i edycji ZPI.</param>
    /// <param name="summaryRepository">Repozytorium fiszek projektowych oraz słownika technologii.</param>
    /// <param name="timeProvider">Dostawca bieżącego czasu UTC do weryfikacji terminu granicznego.</param>
    public ProjectSummaryService(IProjectRepository projectRepository, IProjectSummaryRepository summaryRepository, TimeProvider timeProvider)
    {
        _projectRepository = projectRepository;
        _summaryRepository = summaryRepository;
        _timeProvider = timeProvider;
    }

    /// <summary>
    /// Weryfikuje dostęp członka zespołu oraz termin graniczny i przygotowuje dane do formularza fiszki.
    /// </summary>
    /// <param name="currentUser">Kontekst zalogowanego użytkownika.</param>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <returns>Dane formularza lub status błędu (brak uprawnień, brak projektu albo upływ terminu).</returns>
    public async Task<ProjectSummaryFormResult> GetSummaryForEditAsync(UserContextDto currentUser, int projectId)
    {
        var (project, status, errorKey) = await GetAuthorizedStudentProjectAsync(currentUser, projectId);
        if (project is null)
        {
            return status == OperationStatus.NotFound ? ProjectSummaryFormResult.NotFound(errorKey!) : ProjectSummaryFormResult.Forbidden(errorKey!);
        }

        // Weryfikacja terminu granicznego na wejściu do formularza
        var deadline = project.Team.Edition.MaterialsDeadline;
        if (_timeProvider.GetUtcNow() > deadline)
        {
            return ProjectSummaryFormResult.DeadlineExceeded(deadline, ProjectSummaryErrorKeys.DEADLINE_EXCEEDED);
        }

        var existingSummary = await _summaryRepository.GetByProjectIdAsync(projectId, trackChanges: false);
        var availableTechnologies = await _summaryRepository.GetAllTechnologiesAsync();

        var dto = new ProjectSummaryEditDto
        {
            ProjectId = project.Id,
            ProjectTopic = project.Topic,
            IsNew = existingSummary is null,
            MaterialsDeadline = deadline,
            LastUploadedAt = existingSummary?.UploadedAt,
            AssumptionsPl = existingSummary?.Assumptions.Pl ?? string.Empty,
            AssumptionsEn = existingSummary?.Assumptions.En ?? string.Empty,
            ObjectivesPl = existingSummary?.Objectives.Pl ?? string.Empty,
            ObjectivesEn = existingSummary?.Objectives.En ?? string.Empty,
            ResultsPl = existingSummary?.Results.Pl ?? string.Empty,
            ResultsEn = existingSummary?.Results.En ?? string.Empty,
            SelectedTechnologies = existingSummary is null
                ? new List<string>()
                : existingSummary.SummaryTechnologies
                    .Select(st => st.Technology.Name)
                    .OrderBy(name => name)
                    .ToList(),
            AvailableTechnologies = availableTechnologies.Select(t => t.Name).ToList()
        };

        return ProjectSummaryFormResult.Ok(dto);
    }

    /// <summary>
    /// Ponownie weryfikuje termin graniczny, waliduje pola formularza i zapisuje fiszkę wraz z technologiami.
    /// </summary>
    /// <param name="currentUser">Kontekst zalogowanego użytkownika.</param>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <param name="dto">Dane przesłane z formularza fiszki projektowej.</param>
    /// <returns>Wynik zapisu z datą przesłania lub ze słownikiem błędów walidacji albo przekroczenia terminu.</returns>
    public async Task<ProjectSummarySaveResult> SaveSummaryAsync(UserContextDto currentUser, int projectId, ProjectSummarySaveDto dto)
    {
        var (project, status, errorKey) = await GetAuthorizedStudentProjectAsync(currentUser, projectId);
        if (project is null)
        {
            return status == OperationStatus.NotFound ? ProjectSummarySaveResult.NotFound(errorKey!) : ProjectSummarySaveResult.Forbidden(errorKey!);
        }

        // Ponowna weryfikacja terminu granicznego przy zapisie (gdy termin minął w trakcie edycji)
        var nowUtc = _timeProvider.GetUtcNow();
        var deadline = project.Team.Edition.MaterialsDeadline;
        if (nowUtc > deadline)
        {
            return ProjectSummarySaveResult.DeadlineExceeded(deadline, ProjectSummaryErrorKeys.DEADLINE_EXCEEDED);
        }

        var cleanedTechnologies = CleanTechnologyNames(dto.Technologies);
        var fieldErrors = ValidateSummary(dto, cleanedTechnologies);
        if (fieldErrors.Count > 0)
        {
            return ProjectSummarySaveResult.ValidationFailed(fieldErrors);
        }

        var finalTechnologies = await ResolveTechnologiesAsync(cleanedTechnologies);

        var summary = await _summaryRepository.GetByProjectIdAsync(projectId, trackChanges: true);
        if (summary is null)
        {
            summary = new ProjectSummary
            {
                ProjectId = projectId,
                MaterialType = MaterialType.ProjectSummary,
                UploadedAt = nowUtc,
                Assumptions = new LocalizedText { Pl = dto.AssumptionsPl!.Trim(), En = dto.AssumptionsEn!.Trim() },
                Objectives = new LocalizedText { Pl = dto.ObjectivesPl!.Trim(), En = dto.ObjectivesEn!.Trim() },
                Results = new LocalizedText { Pl = dto.ResultsPl!.Trim(), En = dto.ResultsEn!.Trim() }
            };

            foreach (var tech in finalTechnologies)
            {
                summary.SummaryTechnologies.Add(new ProjectSummaryTechnology { Summary = summary, Technology = tech });
            }

            await _summaryRepository.AddSummaryAsync(summary);
        }
        else
        {
            summary.UploadedAt = nowUtc;
            summary.Assumptions.Pl = dto.AssumptionsPl!.Trim();
            summary.Assumptions.En = dto.AssumptionsEn!.Trim();
            summary.Objectives.Pl = dto.ObjectivesPl!.Trim();
            summary.Objectives.En = dto.ObjectivesEn!.Trim();
            summary.Results.Pl = dto.ResultsPl!.Trim();
            summary.Results.En = dto.ResultsEn!.Trim();

            SyncTechnologies(summary, finalTechnologies);
        }

        await _summaryRepository.SaveChangesAsync();

        return ProjectSummarySaveResult.Ok(nowUtc);
    }

    /// <summary>
    /// Weryfikuje, czy zalogowany użytkownik ma rolę członka zespołu i należy do wskazanego projektu.
    /// </summary>
    private async Task<(Project? Project, OperationStatus Status, string? ErrorKey)> GetAuthorizedStudentProjectAsync(UserContextDto currentUser, int projectId)
    {
        if (!currentUser.IsTeamMember)
        {
            return (null, OperationStatus.Forbidden, ProjectSummaryErrorKeys.FORBIDDEN);
        }

        var project = await _projectRepository.GetProjectByIdWithMaterialsAsync(projectId);
        if (project is null)
        {
            return (null, OperationStatus.NotFound, ProjectSummaryErrorKeys.PROJECT_NOT_FOUND);
        }

        var isMemberOfTeam = project.Team.Members.Any(m => m.UserRole.UserId == currentUser.UserId);
        if (!isMemberOfTeam)
        {
            return (null, OperationStatus.Forbidden, ProjectSummaryErrorKeys.FORBIDDEN);
        }

        return (project, OperationStatus.Success, null);
    }

    /// <summary>
    /// Oczyszcza nazwy technologii z białych znaków i usuwa duplikaty bez rozróżniania wielkości liter.
    /// </summary>
    private static List<string> CleanTechnologyNames(List<string>? technologies)
    {
        if (technologies is null)
        {
            return new List<string>();
        }

        return technologies.Where(t => !string.IsNullOrWhiteSpace(t)).Select(t => t.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>
    /// Waliduje wszystkie sześć pól tekstowych oraz listę technologii i zwraca błędy dla kazdego pola.
    /// </summary>
    private static Dictionary<string, string> ValidateSummary(ProjectSummarySaveDto dto, List<string> cleanedTechnologies)
    {
        var errors = new Dictionary<string, string>();

        if (string.IsNullOrWhiteSpace(dto.AssumptionsPl))
        {
            errors["AssumptionsPl"] = ProjectSummaryErrorKeys.ASSUMPTIONS_PL_REQUIRED;
        }

        if (string.IsNullOrWhiteSpace(dto.AssumptionsEn))
        {
            errors["AssumptionsEn"] = ProjectSummaryErrorKeys.ASSUMPTIONS_EN_REQUIRED;
        }

        if (string.IsNullOrWhiteSpace(dto.ObjectivesPl))
        {
            errors["ObjectivesPl"] = ProjectSummaryErrorKeys.OBJECTIVES_PL_REQUIRED;
        }

        if (string.IsNullOrWhiteSpace(dto.ObjectivesEn))
        {
            errors["ObjectivesEn"] = ProjectSummaryErrorKeys.OBJECTIVES_EN_REQUIRED;
        }

        if (string.IsNullOrWhiteSpace(dto.ResultsPl))
        {
            errors["ResultsPl"] = ProjectSummaryErrorKeys.RESULTS_PL_REQUIRED;
        }

        if (string.IsNullOrWhiteSpace(dto.ResultsEn))
        {
            errors["ResultsEn"] = ProjectSummaryErrorKeys.RESULTS_EN_REQUIRED;
        }

        if (cleanedTechnologies.Count == 0)
        {
            errors["Technologies"] = ProjectSummaryErrorKeys.TECHNOLOGIES_REQUIRED;
        }
        else if (cleanedTechnologies.Any(t => t.Length > MAX_TECHNOLOGY_NAME_LENGTH))
        {
            errors["Technologies"] = ProjectSummaryErrorKeys.TECHNOLOGY_TOO_LONG;
        }

        return errors;
    }

    /// <summary>
    /// Dopasowuje istniejące technologie ze słownika i tworzy nowe encje dla brakujących nazw.
    /// </summary>
    private async Task<List<Technology>> ResolveTechnologiesAsync(List<string> cleanedTechnologies)
    {
        var existingTechnologies = await _summaryRepository.FindTechnologiesByNamesAsync(cleanedTechnologies);
        var existingNames = new HashSet<string>(existingTechnologies.Select(t => t.Name), StringComparer.OrdinalIgnoreCase);
        var newTechnologies = cleanedTechnologies
            .Where(name => !existingNames.Contains(name))
            .Select(name => new Technology { Name = name })
            .ToList();

        if (newTechnologies.Count > 0)
        {
            await _summaryRepository.AddTechnologiesAsync(newTechnologies);
        }

        var finalTechnologies = new List<Technology>(existingTechnologies.Count + newTechnologies.Count);
        finalTechnologies.AddRange(existingTechnologies);
        finalTechnologies.AddRange(newTechnologies);
        return finalTechnologies;
    }

    /// <summary>
    /// Synchronizuje powiązania technologii przy edycji istniejącej fiszki (odpina usunięte i dopina nowe).
    /// </summary>
    private static void SyncTechnologies(ProjectSummary summary, List<Technology> finalTechnologies)
    {
        var desiredNames = new HashSet<string>(finalTechnologies.Select(t => t.Name), StringComparer.OrdinalIgnoreCase);
        var toRemove = summary.SummaryTechnologies
            .Where(st => !desiredNames.Contains(st.Technology.Name))
            .ToList();

        foreach (var item in toRemove)
        {
            summary.SummaryTechnologies.Remove(item);
        }

        var currentNames = new HashSet<string>(summary.SummaryTechnologies.Select(st => st.Technology.Name), StringComparer.OrdinalIgnoreCase);

        foreach (var tech in finalTechnologies)
        {
            if (!currentNames.Contains(tech.Name))
            {
                summary.SummaryTechnologies.Add(new ProjectSummaryTechnology { SummaryId = summary.Id, Technology = tech });
            }
        }
    }
}