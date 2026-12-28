using System.Text;
using ZpiConnect.BusinessLogic.DTOs.Materials;
using ZpiConnect.BusinessLogic.Services;

namespace ZpiConnect.UnitTests.Materials;

public class SummaryPdfGeneratorServiceTests
{
    [Fact]
    public void Generate_ValidSummary_ReturnsValidPdfBytes()
    {
        // Arrange
        var generator = new SummaryPdfGeneratorService();
        var summary = new ProjectSummaryViewDto
        {
            ProjectId = 1,
            ProjectTopic = "ZPI Connect — system wsparcia wydarzenia ZPI-Day",
            TeamName = "Zespół ZPI-04",
            AcademicYear = "2026/2027",
            UploadedAt = new DateTimeOffset(2026, 12, 28, 16, 0, 0, TimeSpan.FromHours(1)),
            AssumptionsPl = "Założenia testowe z polskimi znakami: ą ć ę ł ń ó ś ź ż.",
            AssumptionsEn = "Test assumptions in English.",
            ObjectivesPl = "Centralizacja obiegu materiałów projektowych.",
            ObjectivesEn = "Centralizing project materials workflow.",
            ResultsPl = "Wytworzono aplikację webową w ASP.NET Core MVC.",
            ResultsEn = "Delivered an ASP.NET Core MVC web application.",
            Technologies = new List<string> { "C#", ".NET 10", "PostgreSQL", "EF Core" }
        };

        // Act
        var pdfBytes = generator.Generate(summary);

        // Assert
        Assert.NotNull(pdfBytes);
        Assert.NotEmpty(pdfBytes);

        // Każdy poprawny plik PDF zaczyna się od znaków "%PDF"
        var header = Encoding.ASCII.GetString(pdfBytes, 0, 4);
        Assert.Equal("%PDF", header);

        // Tymczasowo do podglądu (usuń po obejrzeniu wyglądu przed commitem):
        File.WriteAllBytes("/tmp/fiszka_podglad.pdf", pdfBytes);
        // w konsoli:
        // dotnet test tests/ZpiConnect.UnitTests --filter SummaryPdfGeneratorServiceTests && open /tmp/fiszka_podglad.pdf
    }
}