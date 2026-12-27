using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Projects;

namespace ZpiConnect.DataAccess.Configurations.Projects;

/// <summary>
/// Konfiguracja mapowania encji ProjectFile na tabelę project_files dla plakatów oraz prezentacji.
/// </summary>
public class ProjectFileConfiguration : IEntityTypeConfiguration<ProjectFile>
{
    /// <summary>
    /// Mapuje tabelę potomną TPT, warunek dodatniego rozmiaru pliku oraz relację do słownika formatów plików.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji ProjectFile w EF Core.</param>
    public void Configure(EntityTypeBuilder<ProjectFile> builder)
    {
        builder.ToTable("project_files", tb =>
        {
            tb.Property(f => f.Id).HasColumnName("material_id");
            tb.HasCheckConstraint("pfl_size_mb_ck", "size_mb > 0");
        });

        builder.Property(f => f.FileFormatId)
            .HasColumnName("file_format_id")
            .IsRequired();

        builder.Property(f => f.SizeMb)
            .HasColumnName("size_mb")
            .IsRequired();

        builder.Property(f => f.FileName)
            .HasColumnName("file_name")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(f => f.FilePath)
            .HasColumnName("file_path")
            .HasMaxLength(500)
            .IsRequired();

        builder.HasOne(f => f.FileFormat)
            .WithMany(ff => ff.ProjectFiles)
            .HasForeignKey(f => f.FileFormatId)
            .HasConstraintName("pfl_file_format_id_fk")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
