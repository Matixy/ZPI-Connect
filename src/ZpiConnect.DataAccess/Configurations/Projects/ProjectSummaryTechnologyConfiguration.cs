using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Projects;

namespace ZpiConnect.DataAccess.Configurations.Projects;

/// <summary>
/// Konfiguracja mapowania encji ProjectSummaryTechnology na tabelę łączącą project_summary_technologies.
/// </summary>
public class ProjectSummaryTechnologyConfiguration : IEntityTypeConfiguration<ProjectSummaryTechnology>
{
    /// <summary>
    /// Definiuje klucz złożony oraz relacje wiele do wielu między fiszką projektową a technologiami.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji ProjectSummaryTechnology w EF Core.</param>
    public void Configure(EntityTypeBuilder<ProjectSummaryTechnology> builder)
    {
        builder.ToTable("project_summary_technologies");

        builder.HasKey(pst => new { pst.SummaryId, pst.TechnologyId })
            .HasName("pst_pk");

        builder.Property(pst => pst.SummaryId)
            .HasColumnName("summary_id");

        builder.Property(pst => pst.TechnologyId)
            .HasColumnName("technology_id");

        builder.HasOne(pst => pst.Summary)
            .WithMany(s => s.SummaryTechnologies)
            .HasForeignKey(pst => pst.SummaryId)
            .HasConstraintName("pst_summary_id_fk")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pst => pst.Technology)
            .WithMany(t => t.SummaryTechnologies)
            .HasForeignKey(pst => pst.TechnologyId)
            .HasConstraintName("pst_technology_id_fk")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
