using ZpiConnect.BusinessLogic.DTOs.Common;
using ZpiConnect.BusinessLogic.DTOs.Materials;
using ZpiConnect.BusinessLogic.Services.Interfaces;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.BusinessLogic.Services.Strategies;

/// <summary>
/// Strategia przygotowania do pobrania dwujęzycznej fiszki projektowej w postaci wygenerowanego pliku PDF.
/// </summary>
public class SummaryPdfDownloadStrategy : IMaterialDownloadStrategy
{
    private readonly IProjectRepository _projectRepository;
    private readonly IProjectSummaryRepository _summaryRepository;
    private readonly ISummaryPdfGenerator _pdfGenerator;

    /// <summary>
    /// Tworzy instancję strategii z repozytoriami danych oraz generatorem dokumentu PDF.
    /// </summary>
    /// <param name="projectRepository">Repozytorium projektów służące do pobrania danych projektu i zespołu.</param>
    /// <param name="summaryRepository">Repozytorium fiszek projektowych.</param>
    /// <param name="pdfGenerator">Generator dokumentu PDF z danych fiszki.</param>
    public SummaryPdfDownloadStrategy(IProjectRepository projectRepository, IProjectSummaryRepository summaryRepository, ISummaryPdfGenerator pdfGenerator)
    {
        _projectRepository = projectRepository;
        _summaryRepository = summaryRepository;
        _pdfGenerator = pdfGenerator;
    }

    /// <summary>
    /// Określa, że ta strategia obsługuje wyłącznie fiszkę projektową.
    /// </summary>
    /// <param name="materialType">Rodzaj materiału projektowego.</param>
    /// <returns>Wartość true dla fiszki projektowej, w przeciwnym razie false.</returns>
    public bool CanHandle(MaterialType materialType)
    {
        return materialType == MaterialType.ProjectSummary;
    }

    /// <summary>
    /// Pobiera dane projektu i fiszki z bazy, generuje plik PDF w pamięci i zwraca go jako FileContentDto.
    /// </summary>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <param name="materialType">Rodzaj materiału (oczekiwany ProjectSummary).</param>
    /// <param name="contentRootPath">Ścieżka katalogu aplikacji wymagana przez wspólny interfejs strategii (nieużywana przy generowaniu PDF).</param>
    /// <returns>Wygenerowany dokument PDF z typem MIME i nazwą pliku lub status NotFound.</returns>
    public async Task<OperationResult<FileContentDto>> PrepareDownloadAsync(int projectId, MaterialType materialType, string contentRootPath)
    {
        var project = await _projectRepository.GetProjectByIdWithMaterialsAsync(projectId);
        if (project is null)
        {
            return OperationResult<FileContentDto>.NotFound("Project not found");
        }

        var summary = await _summaryRepository.GetByProjectIdAsync(projectId, trackChanges: false);
        if (summary is null)
        {
            return OperationResult<FileContentDto>.NotFound("Project doesn't have summar yet");
        }

        var viewDto = new ProjectSummaryViewDto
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

        var pdfBytes = _pdfGenerator.Generate(viewDto);

        return OperationResult<FileContentDto>.Ok(new FileContentDto
        {
            Content = pdfBytes,
            ContentType = "application/pdf",
            FileName = $"fiszka_projekt_{projectId}.pdf"
        });
    }
}