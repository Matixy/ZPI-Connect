using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ZpiConnect.BusinessLogic.DTOs.Materials;
using ZpiConnect.BusinessLogic.Services.Interfaces;
namespace ZpiConnect.BusinessLogic.Services;

/// <summary>
/// Serwis generujący dokument PDF z dwujęzycznej fiszki projektowej przy użyciu biblioteki QuestPDF.
/// </summary>
public class SummaryPdfGeneratorService : ISummaryPdfGenerator
{
    /// <summary>
    /// Konfiguruje darmową licencję Community dla biblioteki QuestPDF przed pierwszym użyciem generatora.
    /// </summary>
    static SummaryPdfGeneratorService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    /// <summary>
    /// Buduje dwukolumnowy dokument PDF w formacie A4 z treścią fiszki projektowej oraz listą technologii.
    /// </summary>
    /// <param name="summary">Dane fiszki projektowej do wyrenderowania.</param>
    /// <returns>Tablica bajtów wygenerowanego dokumentu PDF.</returns>
    public byte[] Generate(ProjectSummaryViewDto summary)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.8f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(10).LineHeight(1.3f).FontColor(Colors.Black));

                //Nagłówek
                page.Header().PaddingBottom(16).Column(header =>
                {
                    header.Spacing(4);
                    header.Item().AlignCenter().Text("Fiszka projektowa").FontSize(10).Bold();
                    header.Item().AlignCenter().Text(summary.ProjectTopic).FontSize(16).ExtraBold();
                    header.Item()
                        .AlignCenter()
                        .Text($"{summary.TeamName}  |  Edycja {summary.AcademicYear}  |  Ostatnia aktualizacja: {summary.UploadedAt.ToLocalTime():dd.MM.yyyy, HH:mm}")
                        .FontSize(9);
                    header.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                });

                //Główna tresc - 2 kolumny pl/en + karta technologii na dole
                page.Content().Column(col =>
                {
                    col.Spacing(18);
                    col.Item().Row(row =>
                    {
                        row.Spacing(16);
                        row.RelativeItem().Element(c => ComposeLanguageCard(
                            c,
                            "Wersja polska",
                            ("Założenia", summary.AssumptionsPl),
                            ("Cele", summary.ObjectivesPl),
                            ("Rezultaty", summary.ResultsPl)));

                        row.RelativeItem().Element(c => ComposeLanguageCard(
                            c,
                            "English version",
                            ("Assumptions", summary.AssumptionsEn),
                            ("Objectives", summary.ObjectivesEn),
                            ("Results", summary.ResultsEn)));
                    });

                    // Karta z technologiami
                    col.Item()
                        .Border(1)
                        .BorderColor(Colors.Grey.Lighten1)
                        .Padding(14)
                        .Column(techCol =>
                        {
                            techCol.Spacing(10);
                            techCol.Item().Text("Wykorzystane technologie").AlignCenter().Bold().FontSize(12);
                            techCol.Item().Inlined(inlined =>
                            {
                                inlined.Spacing(6);
                                inlined.VerticalSpacing(6);
                                inlined.AlignCenter();

                                foreach (var tech in summary.Technologies)
                                {
                                    inlined.Item()
                                        .Background(Colors.Grey.Lighten3)
                                        .Border(0.5f)
                                        .BorderColor(Colors.Grey.Lighten1)
                                        .PaddingVertical(4)
                                        .PaddingHorizontal(9)
                                        .Text(tech)
                                        .FontSize(9);
                                }
                            });
                        });
                });

                // stopka
                page.Footer().Column(footer =>
                {
                    footer.Item().PaddingBottom(6).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten1);
                    footer.Item().AlignCenter().Text(x =>
                    {
                        x.DefaultTextStyle(t => t.FontSize(9).FontColor(Colors.Black));
                        x.Span("Strona ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });
            });
        });

        return document.GeneratePdf();
    }

    /// <summary>
    /// Renderuje pojedynczą kartę językową z nagłówkiem oraz sekcjami tekstu (założenia, cele, rezultaty).
    /// </summary>
    /// <param name="container">Kontener QuestPDF, w którym zostanie narysowana karta.</param>
    /// <param name="cardTitle">Tytuł karty wersji językowej.</param>
    /// <param name="sections">Tablica par nagłówek i treść dla kolejnych sekcji fiszki.</param>
    private static void ComposeLanguageCard(IContainer container, string cardTitle, params (string Heading, string Body)[] sections)
    {
        container
            .Border(1)
            .BorderColor(Colors.Grey.Lighten1)
            .Padding(14)
            .Column(col =>
            {
                col.Spacing(15);
                col.Item().Text(cardTitle).AlignCenter().ExtraBold().FontSize(14);
                col.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten1);

                foreach (var (heading, body) in sections)
                {
                    col.Item().Column(section =>
                    {
                        section.Spacing(6);
                        section.Item().Text(heading).AlignCenter().Bold().FontSize(12);
                        section.Item().Text(body).FontSize(9.5f);
                    });
                }
            });
    }

}