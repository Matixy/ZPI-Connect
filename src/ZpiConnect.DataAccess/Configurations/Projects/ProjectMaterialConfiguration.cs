using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Projects;

namespace ZpiConnect.DataAccess.Configurations.Projects;

/// <summary>
/// Konfiguracja bazowej encji ProjectMaterial na tabelę project_materials ze strategią dziedziczenia TPT.
/// </summary>
public class ProjectMaterialConfiguration : IEntityTypeConfiguration<ProjectMaterial>
{
    /// <summary>
    /// Włącza strategię TPT, definiuje kolumny, relację z projektem oraz limit jednego materiału danego typu na projekt.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji ProjectMaterial w EF Core.</param>
    public void Configure(EntityTypeBuilder<ProjectMaterial> builder)
    {
        // TPT (Table-Per-Type): każda klasa w hierarchii dziedziczenia ma osobną tabelę w bazie (wspólne kolumny w project_materials, specyficzne w podtabelach łączonych przez id).
        builder.UseTptMappingStrategy();
        builder.ToTable("project_materials");

        builder.HasKey(m => m.Id)
            .HasName("pmt_id_pk");

        builder.Property(m => m.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(m => m.ProjectId)
            .HasColumnName("project_id")
            .IsRequired();

        builder.Property(m => m.MaterialType)
            .HasColumnName("material_type")
            .HasColumnType("material_type")
            .IsRequired();

        builder.Property(m => m.UploadedAt)
            .HasColumnName("uploaded_at")
            .IsRequired();

        // Projekt może mieć maksymalnie jedną fiszkę, jeden plakat i jedną prezentację
        builder.HasIndex(m => new { m.ProjectId, m.MaterialType })
            .IsUnique()
            .HasDatabaseName("pmt_project_type_uk");

        builder.HasIndex(m => m.ProjectId)
            .HasDatabaseName("idx_project_materials_project_id");

        builder.HasOne(m => m.Project)
            .WithMany(p => p.Materials)
            .HasForeignKey(m => m.ProjectId)
            .HasConstraintName("pmt_project_id_fk")
            .OnDelete(DeleteBehavior.Cascade);
    }
}