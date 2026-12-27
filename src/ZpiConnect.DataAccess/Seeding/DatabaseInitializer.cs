using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ZpiConnect.DataAccess.Seeding;

/// <summary>
/// Klasa pomocnicza uruchamiająca automatyczne migracje EF Core oraz seedowanie bazy przy starcie aplikacji.
/// </summary>
public static class DatabaseInitializer
{
    /// <summary>
    /// Stosuje wszystkie oczekujące migracje do bazy PostgreSQL i wywołuje DbSeeder.
    /// </summary>
    /// <param name="serviceProvider">Dostawca usług kontenera zależności aplikacji.</param>
    public static async Task InitializeDatabaseAsync(this IServiceProvider serviceProvider)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ZpiDbContext>();

        await context.Database.MigrateAsync();
        await DbSeeder.SeedAsync(context);
    }
}
