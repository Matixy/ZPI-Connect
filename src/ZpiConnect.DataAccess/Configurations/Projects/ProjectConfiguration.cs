using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Projects;

namespace ZpiConnect.DataAccess.Configurations.Projects;

/// <summary>
/// Konfiguracja mapowania encji Project na tabelę projects w bazie danych.
/// </summary>
public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    /// <summary>
    /// Definiuje kolumny oraz relację jeden do jednego między projektem a zespołem projektowym.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji Project w EF Core.</param>
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("projects");

        builder.HasKey(p => p.Id)
            .HasName("prj_id_pk");

        builder.Property(p => p.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(p => p.TeamId)
            .HasColumnName("team_id")
            .IsRequired();

        builder.Property(p => p.Topic)
            .HasColumnName("topic")
            .HasMaxLength(300)
            .IsRequired();

        builder.HasIndex(p => p.TeamId)
            .IsUnique()
            .HasDatabaseName("prj_team_id_uk");

        builder.HasOne(p => p.Team)
            .WithOne(t => t.Project)
            .HasForeignKey<Project>(p => p.TeamId)
            .HasConstraintName("prj_team_id_fk")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
