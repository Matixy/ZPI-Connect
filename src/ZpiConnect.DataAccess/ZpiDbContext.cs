using Microsoft.EntityFrameworkCore;
using Npgsql.NameTranslation;
using ZpiConnect.Domain.Entities.Events;
using ZpiConnect.Domain.Entities.Projects;
using ZpiConnect.Domain.Entities.Users;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.DataAccess;

/// <summary>
/// Główny kontekst bazy danych EF Core dla aplikacji ZPI Connect.
/// </summary>
public class ZpiDbContext : DbContext
{
    /// <summary>
    /// Tworzy instancję kontekstu bazy danych z przekazanymi opcjami połączenia.
    /// </summary>
    /// <param name="options">Opcje konfiguracji kontekstu EF Core.</param>
    public ZpiDbContext(DbContextOptions<ZpiDbContext> options) : base(options) { }

    /// <summary>Tabela użytkowników systemu.</summary>
    public DbSet<User> Users => Set<User>();
    /// <summary>Tabela słownikowa ról w systemie.</summary>
    public DbSet<Role> Roles => Set<Role>();
    /// <summary>Tabela przypisań ról do użytkowników.</summary>
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    /// <summary>Tabela członków zespołów projektowych.</summary>
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();

    /// <summary>Tabela edycji kursu ZPI.</summary>
    public DbSet<ZpiEdition> ZpiEditions => Set<ZpiEdition>();
    /// <summary>Tabela komisji oceniających dla edycji ZPI.</summary>
    public DbSet<EvaluationCommittee> EvaluationCommittees => Set<EvaluationCommittee>();
    /// <summary>Tabela członków komisji oceniających.</summary>
    public DbSet<CommitteeMember> CommitteeMembers => Set<CommitteeMember>();
    /// <summary>Tabela harmonogramów wydarzenia ZPI-Day.</summary>
    public DbSet<EventSchedule> EventSchedules => Set<EventSchedule>();
    /// <summary>Tabela sal prezentacyjnych.</summary>
    public DbSet<PresentationRoom> PresentationRooms => Set<PresentationRoom>();
    /// <summary>Tabela terminów pokazów zespołów.</summary>
    public DbSet<PresentationSlot> PresentationSlots => Set<PresentationSlot>();
    /// <summary>Tabela przypisań jurorów do konkretnych terminów pokazów.</summary>
    public DbSet<PresentationSlotJuryMember> PresentationSlotJuryMembers => Set<PresentationSlotJuryMember>();

    /// <summary>Tabela zespołów projektowych.</summary>
    public DbSet<ProjectTeam> ProjectTeams => Set<ProjectTeam>();
    /// <summary>Tabela projektów realizowanych przez zespoły.</summary>
    public DbSet<Project> Projects => Set<Project>();
    /// <summary>Tabela słownikowa dopuszczalnych formatów plików.</summary>
    public DbSet<FileFormat> FileFormats => Set<FileFormat>();
    /// <summary>Tabela słownikowa technologii używanych w projektach.</summary>
    public DbSet<Technology> Technologies => Set<Technology>();
    /// <summary>Tabela bazowa materiałów projektowych.</summary>
    public DbSet<ProjectMaterial> ProjectMaterials => Set<ProjectMaterial>();
    /// <summary>Tabela fiszek projektowych.</summary>
    public DbSet<ProjectSummary> ProjectSummaries => Set<ProjectSummary>();
    /// <summary>Tabela powiązań między fiszkami a technologiami.</summary>
    public DbSet<ProjectSummaryTechnology> ProjectSummaryTechnologies => Set<ProjectSummaryTechnology>();
    /// <summary>Tabela plików projektowych dla plakatów i prezentacji.</summary>
    public DbSet<ProjectFile> ProjectFiles => Set<ProjectFile>();
    /// <summary>Tabela prezentacji multimedialnych wraz ze zgodą na publikację.</summary>
    public DbSet<MultimediaPresentation> MultimediaPresentations => Set<MultimediaPresentation>();

    /// <summary>
    /// Konfiguruje typy wyliczeniowe PostgreSQL oraz ładuje wszystkie klasy mapowania tabel.
    /// </summary>
    /// <param name="modelBuilder">Narzędzie budowania modelu bazy danych w EF Core.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // NpgsqlNullNameTranslator zachowuje dokładny PascalCase Polish, ProjectSummary itd zamiast snake_case)
        var noTranslation = new NpgsqlNullNameTranslator();
        modelBuilder.HasPostgresEnum<InterfaceLanguage>(name: "interface_language", nameTranslator: noTranslation);
        modelBuilder.HasPostgresEnum<MaterialType>(name: "material_type", nameTranslator: noTranslation);

        // Automatycznie ładuje wszystkie klasy implementujące IEntityTypeConfiguration<T>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ZpiDbContext).Assembly);
    }
}
