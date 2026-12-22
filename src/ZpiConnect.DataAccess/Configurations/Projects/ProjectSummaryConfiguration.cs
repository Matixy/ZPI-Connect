using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Projects;

namespace ZpiConnect.DataAccess.Configurations.Projects;

/// <summary>
/// Konfiguracja mapowania encji ProjectSummary na tabelę project_summaries przechowującą dwujęzyczną fiszkę projektu.
/// </summary>
public class ProjectSummaryConfiguration : IEntityTypeConfiguration<ProjectSummary>
{
    /// <summary>
    /// Mapuje tabelę potomną TPT z kolumną material_id oraz spłaszcza dwujęzyczne pola założeń, celów i rezultatów.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji ProjectSummary w EF Core.</param>
    public void Configure(EntityTypeBuilder<ProjectSummary> builder)
    {
        builder.ToTable("project_summaries", tb =>
        {
            tb.Property(s => s.Id).HasColumnName("material_id");
        });

        builder.OwnsOne(s => s.Assumptions, owned =>
        {
            owned.Property(t => t.Pl)
                .HasColumnName("assumptions_pl")
                .HasColumnType("text")
                .IsRequired();

            owned.Property(t => t.En)
                .HasColumnName("assumptions_en")
                .HasColumnType("text")
                .IsRequired();
        });
        builder.Navigation(s => s.Assumptions).IsRequired();

        builder.OwnsOne(s => s.Objectives, owned =>
        {
            owned.Property(t => t.Pl)
                .HasColumnName("objectives_pl")
                .HasColumnType("text")
                .IsRequired();

            owned.Property(t => t.En)
                .HasColumnName("objectives_en")
                .HasColumnType("text")
                .IsRequired();
        });
        builder.Navigation(s => s.Objectives).IsRequired();

        builder.OwnsOne(s => s.Results, owned =>
        {
            owned.Property(t => t.Pl)
                .HasColumnName("results_pl")
                .HasColumnType("text")
                .IsRequired();

            owned.Property(t => t.En)
                .HasColumnName("results_en")
                .HasColumnType("text")
                .IsRequired();
        });
        builder.Navigation(s => s.Results).IsRequired();
    }
}