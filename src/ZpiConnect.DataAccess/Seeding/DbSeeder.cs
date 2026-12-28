using Microsoft.EntityFrameworkCore;
using ZpiConnect.Domain.Entities.Events;
using ZpiConnect.Domain.Entities.Projects;
using ZpiConnect.Domain.Entities.Users;
using ZpiConnect.Domain.Enums;
using ZpiConnect.Domain.ValueObjects;

namespace ZpiConnect.DataAccess.Seeding;

/// <summary>
/// Klasa odpowiedzialna za wstępne wypełnienie wszystkich tabel bazy danych słownikami
/// oraz spójnym zestawem danych testowych (Mock SSO, edycje, komisje, zespoły, materiały, harmonogram).
/// </summary>
public static class DbSeeder
{
    /// <summary>
    /// Dodaje komplet danych początkowych i testowych, jeśli baza danych jest jeszcze pusta.
    /// </summary>
    /// <param name="context">Kontekst bazy danych EF Core.</param>
    public static async Task SeedAsync(ZpiDbContext context)
    {
        // Idempotentność: jeśli role już istnieją, nie wstawiamy danych testowych drugi raz.
        if (await context.Roles.AnyAsync())
        {
            return;
        }

        // Słowniki podstawowe (role, formaty plików, technologie)
        var roleOrganizer = new Role { Name = RoleNames.ZPI_ORGANIZER };
        var roleSupervisor = new Role { Name = RoleNames.SUPERVISOR };
        var roleCommissionMember = new Role { Name = RoleNames.COMMISSION_MEMBER };
        var roleCommissionChair = new Role { Name = RoleNames.COMMISSION_CHAIR };
        var roleTeamMember = new Role { Name = RoleNames.TEAM_MEMBER };
        var roleCoordinator = new Role { Name = RoleNames.ENROLLMENT_COORDINATOR };

        await context.Roles.AddRangeAsync(
            roleOrganizer,
            roleSupervisor,
            roleCommissionMember,
            roleCommissionChair,
            roleTeamMember,
            roleCoordinator);

        var pdfFormat = new FileFormat { Extension = ".pdf", MaxSizeMb = 50.0 };
        var pngFormat = new FileFormat { Extension = ".png", MaxSizeMb = 10.0 };
        await context.FileFormats.AddRangeAsync(pdfFormat, pngFormat);

        var techCSharp = new Technology { Name = "C#" };
        var techDotNet = new Technology { Name = ".NET" };
        var techPostgres = new Technology { Name = "PostgreSQL" };
        var techReact = new Technology { Name = "React" };
        var techTypeScript = new Technology { Name = "TypeScript" };
        var techDocker = new Technology { Name = "Docker" };
        var techPython = new Technology { Name = "Python" };
        var techHtml = new Technology { Name = "HTML" };
        var techCss = new Technology { Name = "CSS" };

        await context.Technologies.AddRangeAsync(
            techCSharp,
            techDotNet,
            techPostgres,
            techReact,
            techTypeScript,
            techDocker,
            techPython,
            techHtml,
            techCss);

        // Edycje ZPI (1 archiwalna + 1 bieżąca aktywna)
        var archivedEdition = new ZpiEdition
        {
            AcademicYear = "2025/2026",
            MaterialsDeadline = new DateTimeOffset(2026, 6, 5, 21, 59, 0, TimeSpan.Zero),
            GradesDeadline = new DateTimeOffset(2026, 6, 19, 16, 0, 0, TimeSpan.Zero)
        };
        var activeEdition = new ZpiEdition
        {
            AcademicYear = "2026/2027",
            MaterialsDeadline = new DateTimeOffset(2027, 6, 4, 21, 59, 0, TimeSpan.Zero),
            GradesDeadline = new DateTimeOffset(2027, 6, 18, 16, 0, 0, TimeSpan.Zero)
        };
        await context.ZpiEditions.AddRangeAsync(archivedEdition, activeEdition);

        // użytkownicy testowi Mock SSO (1 rola robocza na konto)
        var orgUser = new User { FirstName = "Anna", LastName = "Nowak", Email = "anna.nowak@pwr.edu.pl" };
        var sup1User = new User { FirstName = "Marek", LastName = "Nowak", Email = "marek.nowak@pwr.edu.pl" };
        var sup2User = new User { FirstName = "Ewa", LastName = "Zielińska", Email = "ewa.zielinska@pwr.edu.pl" };
        var chairUser = new User { FirstName = "Kamil", LastName = "Nowak", Email = "kamil.nowak@pwr.edu.pl" };
        var jury1User = new User { FirstName = "Adam", LastName = "Nowak", Email = "adam.nowak@pwr.edu.pl" };
        var jury2User = new User { FirstName = "Anna", LastName = "Wiśniewska", Email = "anna.wisniewska@pwr.edu.pl" };
        var jury3User = new User { FirstName = "Krzysztof", LastName = "Mazur", Email = "krzysztof.mazur@pwr.edu.pl" };
        var jury4User = new User { FirstName = "Karolina", LastName = "Lis", Email = "karolina.lis@pwr.edu.pl" };
        var jury5User = new User { FirstName = "Artur", LastName = "Król", Email = "artur.krol@pwr.edu.pl" };

        // Studenci: ZPI-04 (komplet), ZPI-11 (brak fiszki i plakatu), ZPI-19 (komplet), ZPI-01 (archiwalna 2025/2026)
        var stu1 = new User { FirstName = "Tomasz", LastName = "Kowalski", Email = "tomasz.kowalski@student.pwr.edu.pl" };
        var stu2 = new User { FirstName = "Julia", LastName = "Wójcik", Email = "julia.wojcik@student.pwr.edu.pl" };
        var stu3 = new User { FirstName = "Piotr", LastName = "Kamiński", Email = "piotr.kaminski@student.pwr.edu.pl" };

        var stu4 = new User { FirstName = "Tomasz", LastName = "Kot", Email = "tomasz.kot@student.pwr.edu.pl" };
        var stu5 = new User { FirstName = "Natalia", LastName = "Lewandowska", Email = "natalia.lewandowska@student.pwr.edu.pl" };
        var stu6 = new User { FirstName = "Michał", LastName = "Szymański", Email = "michal.szymanski@student.pwr.edu.pl" };

        var stu7 = new User { FirstName = "Jakub", LastName = "Dąbrowski", Email = "jakub.dabrowski@student.pwr.edu.pl" };
        var stu8 = new User { FirstName = "Zofia", LastName = "Kozłowska", Email = "zofia.kozlowska@student.pwr.edu.pl" };
        var stu9 = new User { FirstName = "Kacper", LastName = "Jankowski", Email = "kacper.jankowski@student.pwr.edu.pl" };

        var stu10 = new User { FirstName = "Alicja", LastName = "Woźniak", Email = "alicja.wozniak@student.pwr.edu.pl" };
        var stu11 = new User { FirstName = "Filip", LastName = "Kaczmarek", Email = "filip.kaczmarek@student.pwr.edu.pl" };
        var stu12 = new User { FirstName = "Wiktoria", LastName = "Piotrowska", Email = "wiktoria.piotrowska@student.pwr.edu.pl" };

        await context.Users.AddRangeAsync(
            orgUser, sup1User, sup2User, chairUser,
            jury1User, jury2User, jury3User, jury4User, jury5User,
            stu1, stu2, stu3, stu4, stu5, stu6, stu7, stu8, stu9, stu10, stu11, stu12);

        // zapisanie etapu 1
        await context.SaveChangesAsync();

        // Przypisanie ról użytkownikom
        var orgRole = new UserRole { UserId = orgUser.Id, RoleId = roleOrganizer.Id };
        var sup1Role = new UserRole { UserId = sup1User.Id, RoleId = roleSupervisor.Id };
        var sup2Role = new UserRole { UserId = sup2User.Id, RoleId = roleSupervisor.Id }; // 0 zespołów (pusty stan)
        var chairRole = new UserRole { UserId = chairUser.Id, RoleId = roleCommissionChair.Id };
        var jury1Role = new UserRole { UserId = jury1User.Id, RoleId = roleCommissionMember.Id };
        var jury2Role = new UserRole { UserId = jury2User.Id, RoleId = roleCommissionMember.Id };
        var jury3Role = new UserRole { UserId = jury3User.Id, RoleId = roleCommissionMember.Id };
        var jury4Role = new UserRole { UserId = jury4User.Id, RoleId = roleCommissionMember.Id };
        var jury5Role = new UserRole { UserId = jury5User.Id, RoleId = roleCommissionMember.Id };

        var stu1Role = new UserRole { UserId = stu1.Id, RoleId = roleTeamMember.Id };
        var stu2Role = new UserRole { UserId = stu2.Id, RoleId = roleTeamMember.Id };
        var stu3Role = new UserRole { UserId = stu3.Id, RoleId = roleTeamMember.Id };
        var stu4Role = new UserRole { UserId = stu4.Id, RoleId = roleTeamMember.Id };
        var stu5Role = new UserRole { UserId = stu5.Id, RoleId = roleTeamMember.Id };
        var stu6Role = new UserRole { UserId = stu6.Id, RoleId = roleTeamMember.Id };
        var stu7Role = new UserRole { UserId = stu7.Id, RoleId = roleTeamMember.Id };
        var stu8Role = new UserRole { UserId = stu8.Id, RoleId = roleTeamMember.Id };
        var stu9Role = new UserRole { UserId = stu9.Id, RoleId = roleTeamMember.Id };
        var stu10Role = new UserRole { UserId = stu10.Id, RoleId = roleTeamMember.Id };
        var stu11Role = new UserRole { UserId = stu11.Id, RoleId = roleTeamMember.Id };
        var stu12Role = new UserRole { UserId = stu12.Id, RoleId = roleTeamMember.Id };

        await context.UserRoles.AddRangeAsync(
            orgRole, sup1Role, sup2Role, chairRole,
            jury1Role, jury2Role, jury3Role, jury4Role, jury5Role,
            stu1Role, stu2Role, stu3Role, stu4Role, stu5Role, stu6Role,
            stu7Role, stu8Role, stu9Role, stu10Role, stu11Role, stu12Role);

        await context.SaveChangesAsync();

        // Komisje oceniające, zespoły projektowe, sale i harmonogramy
        var committeeActive = new EvaluationCommittee { EditionId = activeEdition.Id, ChairId = chairRole.Id };
        var committeeArchived = new EvaluationCommittee { EditionId = archivedEdition.Id, ChairId = chairRole.Id };

        var team04 = new ProjectTeam { EditionId = activeEdition.Id, SupervisorId = sup1Role.Id, Name = "Zespół ZPI-04" };
        var team11 = new ProjectTeam { EditionId = activeEdition.Id, SupervisorId = sup1Role.Id, Name = "Zespół ZPI-11" };
        var team19 = new ProjectTeam { EditionId = activeEdition.Id, SupervisorId = sup1Role.Id, Name = "Zespół ZPI-19" };
        var teamArchived = new ProjectTeam { EditionId = archivedEdition.Id, SupervisorId = sup1Role.Id, Name = "Zespół ZPI-01" };

        var room125 = new PresentationRoom { Building = "C-13", RoomNumber = "S. 1.25" };
        var room216 = new PresentationRoom { Building = "C-13", RoomNumber = "S. 2.16" };

        var scheduleActive = new EventSchedule
        {
            EditionId = activeEdition.Id,
            IsPublished = true,
            PublishedAt = new DateTimeOffset(2026, 12, 1, 11, 0, 0, TimeSpan.Zero)
        };
        var scheduleArchived = new EventSchedule
        {
            EditionId = archivedEdition.Id,
            IsPublished = true,
            PublishedAt = new DateTimeOffset(2026, 6, 1, 10, 0, 0, TimeSpan.Zero)
        }; // 0 terminów (test stanu pustego harmonogramu)

        await context.EvaluationCommittees.AddRangeAsync(committeeActive, committeeArchived);
        await context.ProjectTeams.AddRangeAsync(team04, team11, team19, teamArchived);
        await context.PresentationRooms.AddRangeAsync(room125, room216);
        await context.EventSchedules.AddRangeAsync(scheduleActive, scheduleArchived);
        await context.SaveChangesAsync();

        // Składy komisji oceniających
        await context.CommitteeMembers.AddRangeAsync(
            new CommitteeMember { CommitteeId = committeeActive.Id, CommissionMemberId = jury1Role.Id },
            new CommitteeMember { CommitteeId = committeeActive.Id, CommissionMemberId = jury2Role.Id },
            new CommitteeMember { CommitteeId = committeeActive.Id, CommissionMemberId = jury3Role.Id },
            new CommitteeMember { CommitteeId = committeeActive.Id, CommissionMemberId = jury4Role.Id },
            new CommitteeMember { CommitteeId = committeeActive.Id, CommissionMemberId = jury5Role.Id },
            new CommitteeMember { CommitteeId = committeeArchived.Id, CommissionMemberId = jury1Role.Id },
            new CommitteeMember { CommitteeId = committeeArchived.Id, CommissionMemberId = jury2Role.Id },
            new CommitteeMember { CommitteeId = committeeArchived.Id, CommissionMemberId = jury3Role.Id });

        // Członkowie zespołów (po 3 studentów na zespół)
        await context.TeamMembers.AddRangeAsync(
            new TeamMember { UserRoleId = stu1Role.Id, TeamId = team04.Id, StudentIndex = "275001" },
            new TeamMember { UserRoleId = stu2Role.Id, TeamId = team04.Id, StudentIndex = "275002" },
            new TeamMember { UserRoleId = stu3Role.Id, TeamId = team04.Id, StudentIndex = "275003" },
            new TeamMember { UserRoleId = stu4Role.Id, TeamId = team11.Id, StudentIndex = "275101" },
            new TeamMember { UserRoleId = stu5Role.Id, TeamId = team11.Id, StudentIndex = "275102" },
            new TeamMember { UserRoleId = stu6Role.Id, TeamId = team11.Id, StudentIndex = "275103" },
            new TeamMember { UserRoleId = stu7Role.Id, TeamId = team19.Id, StudentIndex = "275201" },
            new TeamMember { UserRoleId = stu8Role.Id, TeamId = team19.Id, StudentIndex = "275202" },
            new TeamMember { UserRoleId = stu9Role.Id, TeamId = team19.Id, StudentIndex = "275203" },
            new TeamMember { UserRoleId = stu10Role.Id, TeamId = teamArchived.Id, StudentIndex = "265001" },
            new TeamMember { UserRoleId = stu11Role.Id, TeamId = teamArchived.Id, StudentIndex = "265002" },
            new TeamMember { UserRoleId = stu12Role.Id, TeamId = teamArchived.Id, StudentIndex = "265003" });

        // Projekty
        var prj04 = new Project { TeamId = team04.Id, Topic = "ZPI Connect — system wsparcia wydarzenia ZPI-Day" };
        var prj11 = new Project { TeamId = team11.Id, Topic = "IEKG — Analiza sygnału EKG z wykorzystaniem sieci neuronowych" };
        var prj19 = new Project { TeamId = team19.Id, Topic = "FastDelivery — Optymalizator tras miejskiej floty dostawczej" };
        var prjArchived = new Project { TeamId = teamArchived.Id, Topic = "SmartCampus — Asystent nawigacji po kampusie PWr" };

        await context.Projects.AddRangeAsync(prj04, prj11, prj19, prjArchived);

        // Terminy pokazów w edycji 2026/2027 (brak kolizji sal i jurorów)
        var slot1 = new PresentationSlot
        {
            ScheduleId = scheduleActive.Id,
            RoomId = room125.Id,
            TeamId = team04.Id,
            StartTime = new DateTimeOffset(2027, 6, 15, 8, 0, 0, TimeSpan.Zero),
            EndTime = new DateTimeOffset(2027, 6, 15, 8, 20, 0, TimeSpan.Zero)
        };
        var slot2 = new PresentationSlot
        {
            ScheduleId = scheduleActive.Id,
            RoomId = room125.Id,
            TeamId = team11.Id,
            StartTime = new DateTimeOffset(2027, 6, 15, 8, 30, 0, TimeSpan.Zero),
            EndTime = new DateTimeOffset(2027, 6, 15, 8, 50, 0, TimeSpan.Zero)
        };
        var slot3 = new PresentationSlot
        {
            ScheduleId = scheduleActive.Id,
            RoomId = room216.Id,
            TeamId = team19.Id,
            StartTime = new DateTimeOffset(2027, 6, 15, 8, 0, 0, TimeSpan.Zero),
            EndTime = new DateTimeOffset(2027, 6, 15, 8, 20, 0, TimeSpan.Zero)
        };

        await context.PresentationSlots.AddRangeAsync(slot1, slot2, slot3);
        await context.SaveChangesAsync();

        // Obsada komisji w terminach (po 3 jurorów, bez kolizji czasowych, bez oceniania własnych zespołów)
        await context.PresentationSlotJuryMembers.AddRangeAsync(
            new PresentationSlotJuryMember { SlotId = slot1.Id, CommissionMemberId = chairRole.Id },
            new PresentationSlotJuryMember { SlotId = slot1.Id, CommissionMemberId = jury1Role.Id },
            new PresentationSlotJuryMember { SlotId = slot1.Id, CommissionMemberId = jury2Role.Id },
            new PresentationSlotJuryMember { SlotId = slot2.Id, CommissionMemberId = chairRole.Id },
            new PresentationSlotJuryMember { SlotId = slot2.Id, CommissionMemberId = jury1Role.Id },
            new PresentationSlotJuryMember { SlotId = slot2.Id, CommissionMemberId = jury3Role.Id },
            new PresentationSlotJuryMember { SlotId = slot3.Id, CommissionMemberId = jury3Role.Id },
            new PresentationSlotJuryMember { SlotId = slot3.Id, CommissionMemberId = jury4Role.Id },
            new PresentationSlotJuryMember { SlotId = slot3.Id, CommissionMemberId = jury5Role.Id });

        // materiały projektowe (zgodnie ze słownikiem formatów)
        var summary04 = new ProjectSummary
        {
            ProjectId = prj04.Id,
            MaterialType = MaterialType.ProjectSummary,
            UploadedAt = new DateTimeOffset(2026, 11, 18, 13, 20, 0, TimeSpan.Zero),
            Assumptions = new LocalizedText
            {
                Pl = "System zakłada wsparcie realizacji kursu ZPI na Wydziale Informatyki i Telekomunikacji PWr.",
                En = "The system supports the ZPI course at the Faculty of Information and Communication Technology, WUST."
            },
            Objectives = new LocalizedText
            {
                Pl = "Centralizacja obiegu materiałów projektowych, harmonogramu ZPI-Day oraz oceniania.",
                En = "Centralizing project material workflow, ZPI-Day schedule management, and grading."
            },
            Results = new LocalizedText
            {
                Pl = "Wytworzono aplikację webową obsługującą role studenta, opiekuna, komisji oraz organizatora.",
                En = "Delivered a web application supporting students, supervisors, jury members, and organizers."
            }
        };

        var poster04 = new ProjectFile
        {
            ProjectId = prj04.Id,
            MaterialType = MaterialType.ProjectPoster,
            UploadedAt = new DateTimeOffset(2026, 11, 19, 9, 5, 0, TimeSpan.Zero),
            FileFormatId = pdfFormat.Id,
            SizeMb = 4.2,
            FileName = "plakat_zpi04.pdf",
            FilePath = "Storage/samples/plakat_zpi04.pdf"
        };

        var presentation04 = new MultimediaPresentation
        {
            ProjectId = prj04.Id,
            MaterialType = MaterialType.MultimediaPresentation,
            UploadedAt = new DateTimeOffset(2026, 11, 20, 8, 15, 0, TimeSpan.Zero),
            FileFormatId = pdfFormat.Id,
            SizeMb = 18.5,
            FileName = "prezentacja_zpi04.pdf",
            FilePath = "Storage/samples/prezentacja_zpi04.pdf",
            ShareConsent = true
        };

        // ZPI-11 ma celowo tylko prezentację (brak fiszki i plakatu- testy tworzenia fiszki i wyszarzonych przycisków)
        var presentation11 = new MultimediaPresentation
        {
            ProjectId = prj11.Id,
            MaterialType = MaterialType.MultimediaPresentation,
            UploadedAt = new DateTimeOffset(2026, 11, 21, 10, 30, 0, TimeSpan.Zero),
            FileFormatId = pdfFormat.Id,
            SizeMb = 12.1,
            FileName = "prezentacja_zpi11.pdf",
            FilePath = "Storage/samples/prezentacja_zpi11.pdf",
            ShareConsent = false
        };

        var summary19 = new ProjectSummary
        {
            ProjectId = prj19.Id,
            MaterialType = MaterialType.ProjectSummary,
            UploadedAt = new DateTimeOffset(2026, 11, 22, 14, 10, 0, TimeSpan.Zero),
            Assumptions = new LocalizedText
            {
                Pl = "Predykcja czasu przejazdu na podstawie danych historycznych o ruchu miejskim.",
                En = "Travel time prediction based on historical urban traffic data."
            },
            Objectives = new LocalizedText
            {
                Pl = "Skrócenie średniego czasu dostaw przesyłek o minimum 12%.",
                En = "Reducing average parcel delivery time by at least 12%."
            },
            Results = new LocalizedText
            {
                Pl = "Zaimplementowano silnik heurystyczny i wizualizację floty.",
                En = "Implemented a heuristic routing engine and fleet visualization."
            }
        };

        var poster19 = new ProjectFile
        {
            ProjectId = prj19.Id,
            MaterialType = MaterialType.ProjectPoster,
            UploadedAt = new DateTimeOffset(2026, 11, 23, 11, 0, 0, TimeSpan.Zero),
            FileFormatId = pdfFormat.Id,
            SizeMb = 3.8,
            FileName = "plakat_zpi19.pdf",
            FilePath = "Storage/samples/plakat_zpi19.pdf"
        };

        var presentation19 = new MultimediaPresentation
        {
            ProjectId = prj19.Id,
            MaterialType = MaterialType.MultimediaPresentation,
            UploadedAt = new DateTimeOffset(2026, 11, 24, 15, 45, 0, TimeSpan.Zero),
            FileFormatId = pdfFormat.Id,
            SizeMb = 21.0,
            FileName = "prezentacja_zpi19.pdf",
            FilePath = "Storage/samples/prezentacja_zpi19.pdf",
            ShareConsent = false
        };

        // Archiwalny projekt w edycji 2025/2026 (termin już minął- test blokady edycji fiszki)
        var summaryArchived = new ProjectSummary
        {
            ProjectId = prjArchived.Id,
            MaterialType = MaterialType.ProjectSummary,
            UploadedAt = new DateTimeOffset(2026, 5, 20, 8, 0, 0, TimeSpan.Zero),
            Assumptions = new LocalizedText
            {
                Pl = "Aplikacja nawigacyjna dla studentów i gości kampusu PWr.",
                En = "Campus navigation application for WUST students and visitors."
            },
            Objectives = new LocalizedText
            {
                Pl = "Połączenie mapy budynków z wyszukiwarką sal.",
                En = "Integrating a building map with a room search engine."
            },
            Results = new LocalizedText
            {
                Pl = "Wdrożono prototyp dla budynków C-13, D-1 i A-1.",
                En = "Delivered a prototype covering buildings C-13, D-1, and A-1."
            }
        };

        await context.ProjectSummaries.AddRangeAsync(summary04, summary19, summaryArchived);
        await context.ProjectFiles.AddRangeAsync(poster04, poster19);
        await context.MultimediaPresentations.AddRangeAsync(presentation04, presentation11, presentation19);
        await context.SaveChangesAsync();

        // Przypisanie technologii do fiszek projektowych
        await context.ProjectSummaryTechnologies.AddRangeAsync(
            new ProjectSummaryTechnology { SummaryId = summary04.Id, TechnologyId = techReact.Id },
            new ProjectSummaryTechnology { SummaryId = summary04.Id, TechnologyId = techTypeScript.Id },
            new ProjectSummaryTechnology { SummaryId = summary04.Id, TechnologyId = techPostgres.Id },
            new ProjectSummaryTechnology { SummaryId = summary04.Id, TechnologyId = techDocker.Id },
            new ProjectSummaryTechnology { SummaryId = summary04.Id, TechnologyId = techHtml.Id },
            new ProjectSummaryTechnology { SummaryId = summary04.Id, TechnologyId = techCss.Id },
            new ProjectSummaryTechnology { SummaryId = summary19.Id, TechnologyId = techPython.Id },
            new ProjectSummaryTechnology { SummaryId = summary19.Id, TechnologyId = techPostgres.Id },
            new ProjectSummaryTechnology { SummaryId = summary19.Id, TechnologyId = techDocker.Id },
            new ProjectSummaryTechnology { SummaryId = summaryArchived.Id, TechnologyId = techCSharp.Id },
            new ProjectSummaryTechnology { SummaryId = summaryArchived.Id, TechnologyId = techDotNet.Id },
            new ProjectSummaryTechnology { SummaryId = summaryArchived.Id, TechnologyId = techPostgres.Id });

        await context.SaveChangesAsync();
    }
}
