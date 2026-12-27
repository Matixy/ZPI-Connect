using Microsoft.Extensions.DependencyInjection;
using ZpiConnect.DataAccess;
using ZpiConnect.DataAccess.Seeding;

namespace ZpiConnect.BusinessLogic;

/// <summary>
/// Klasa pomocnicza do rejestracji warstwy logiki biznesowej oraz podpięcia warstwy danych.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Rejestruje usługi warstwy logiki biznesowej oraz warstwę dostępu do danych.
    /// </summary>
    /// <param name="services">Kolekcja usług aplikacji.</param>
    /// <param name="connectionString">Ciąg połączenia do bazy PostgreSQL.</param>
    /// <returns>Zaktualizowana kolekcja usług.</returns>
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services, string connectionString)
    {
        services.AddDataAccess(connectionString);

        // Tu w kolejnych etapach zarejestrujemy serwisy (np. IMaterialsService, IProjectSummaryService)

        return services;
    }

    /// <summary>
    /// Uruchamia automatyczną migrację i wstępne zasilenie bazy danych.
    /// </summary>
    /// <param name="serviceProvider">Dostawca usług kontenera zależności aplikacji.</param>
    public static Task InitializeApplicationDatabaseAsync(this IServiceProvider serviceProvider)
    {
        return serviceProvider.InitializeDatabaseAsync();
    }
}
