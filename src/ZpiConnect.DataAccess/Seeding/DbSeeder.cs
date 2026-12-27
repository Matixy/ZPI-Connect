using Microsoft.EntityFrameworkCore;
using ZpiConnect.Domain.Entities.Events;
using ZpiConnect.Domain.Entities.Projects;
using ZpiConnect.Domain.Entities.Users;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.DataAccess.Seeding;

/// <summary>
/// Klasa odpowiedzialna za wstępne wypełnienie bazy danych podstawowymi rekordami słownikowymi.
/// </summary>
public static class DbSeeder
{
    /// <summary>
    /// Dodaje podstawowe role, formaty plików, technologie oraz startową edycję ZPI, jeśli baza jest pusta.
    /// </summary>
    /// <param name="context">Kontekst bazy danych EF Core.</param>
    public static async Task SeedAsync(ZpiDbContext context)
    {
        // Idempotentność: jeśli role już istnieją, nie wstawiamy danych drugi raz
        if (await context.Roles.AnyAsync())
        {
            return;
        }

        // 1. Słownik ról systemowych
        var roles = new List<Role>
        {
            new() { Name = RoleNames.ZPI_ORGANIZER },
            new() { Name = RoleNames.SUPERVISOR },
            new() { Name = RoleNames.COMMISSION_MEMBER },
            new() { Name = RoleNames.COMMISSION_CHAIR },
            new() { Name = RoleNames.TEAM_MEMBER },
            new() { Name = RoleNames.ENROLLMENT_COORDINATOR }
        };
        await context.Roles.AddRangeAsync(roles);

        // 2. Podstawowe formaty plików (plakaty i prezentacje jako PDF / PNG)
        var fileFormats = new List<FileFormat>
        {
            new() { Extension = ".pdf", MaxSizeMb = 50.0 },
            new() { Extension = ".png", MaxSizeMb = 10.0 }
        };
        await context.FileFormats.AddRangeAsync(fileFormats);

        // 3. Podstawowe technologie startowe
        var technologies = new List<Technology>
        {
            new() { Name = "C#" },
            new() { Name = ".NET" },
            new() { Name = "PostgreSQL" }
        };
        await context.Technologies.AddRangeAsync(technologies);

        // 4. Przykładowa aktywna edycja ZPI (Npgsql wymaga offsetu UTC = TimeSpan.Zero dla TIMESTAMPTZ)
        var edition = new ZpiEdition
        {
            AcademicYear = "2026/2027",
            MaterialsDeadline = new DateTimeOffset(2027, 6, 4, 21, 59, 0, TimeSpan.Zero),
            GradesDeadline = new DateTimeOffset(2027, 6, 18, 16, 0, 0, TimeSpan.Zero)
        };
        await context.ZpiEditions.AddAsync(edition);

        // TODO: Rozbudowa danych testowych (użytkownicy Mock SSO, zespoły, projekty, materiały, harmonogram)

        await context.SaveChangesAsync();
    }
}
