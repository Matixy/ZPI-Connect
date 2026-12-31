using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql.NameTranslation;
using ZpiConnect.Domain.Enums;
using ZpiConnect.DataAccess.Repositories.Interfaces;
using ZpiConnect.DataAccess.Repositories;


namespace ZpiConnect.DataAccess;

/// <summary>
/// Klasa pomocnicza do rejestracji warstwy dostępu do danych w kontenerze zależności.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Rejestruje kontekst ZpiDbContext z bazą PostgreSQL, mapowanie typów wyliczeniowych oraz repozytoria.
    /// </summary>
    /// <param name="services">Kolekcja usług aplikacji.</param>
    /// <param name="connectionString">Ciąg połączenia do bazy PostgreSQL.</param>
    /// <returns>Zaktualizowana kolekcja usług.</returns>
    public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
    {
        var noTranslation = new NpgsqlNullNameTranslator();

        services.AddDbContext<ZpiDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.MapEnum<InterfaceLanguage>("interface_language", nameTranslator: noTranslation);
                npgsql.MapEnum<MaterialType>("material_type", nameTranslator: noTranslation);
            }));

        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IProjectSummaryRepository, ProjectSummaryRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IZpiEditionRepository, ZpiEditionRepository>();
        services.AddScoped<IScheduleRepository, ScheduleRepository>();

        return services;
    }
}
