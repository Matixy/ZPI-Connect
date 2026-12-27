using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Projects;

namespace ZpiConnect.DataAccess.Configurations.Projects;

/// <summary>
/// Konfiguracja mapowania encji ProjectTeam na tabelę project_teams w bazie danych.
/// </summary>
public class ProjectTeamConfiguration : IEntityTypeConfiguration<ProjectTeam>
{
    /// <summary>
    /// Definiuje kolumny, relacje z edycją ZPI i opiekunem oraz unikalność nazwy zespołu w ramach edycji.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji ProjectTeam w EF Core.</param>
    public void Configure(EntityTypeBuilder<ProjectTeam> builder)
    {
        builder.ToTable("project_teams");

        builder.HasKey(pt => pt.Id)
            .HasName("ptm_id_pk");

        builder.Property(pt => pt.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(pt => pt.EditionId)
            .HasColumnName("edition_id")
            .IsRequired();

        builder.Property(pt => pt.SupervisorId)
            .HasColumnName("supervisor_id")
            .IsRequired();

        builder.Property(pt => pt.Name)
            .HasColumnName("name")
            .HasMaxLength(150)
            .IsRequired();

        builder.HasIndex(pt => new { pt.EditionId, pt.Name })
            .IsUnique()
            .HasDatabaseName("ptm_edition_name_uk");

        builder.HasIndex(pt => pt.EditionId)
            .HasDatabaseName("idx_project_teams_edition_id");

        builder.HasIndex(pt => pt.SupervisorId)
            .HasDatabaseName("idx_project_teams_supervisor_id");

        builder.HasOne(pt => pt.Edition)
            .WithMany(e => e.Teams)
            .HasForeignKey(pt => pt.EditionId)
            .HasConstraintName("ptm_edition_id_fk")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pt => pt.Supervisor)
            .WithMany(ur => ur.SupervisedTeams)
            .HasForeignKey(pt => pt.SupervisorId)
            .HasConstraintName("ptm_supervisor_id_fk")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
