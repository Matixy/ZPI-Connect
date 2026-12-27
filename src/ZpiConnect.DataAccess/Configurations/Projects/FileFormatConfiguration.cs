using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Projects;

namespace ZpiConnect.DataAccess.Configurations.Projects;

/// <summary>
/// Konfiguracja mapowania encji FileFormat na tabelę słownikową file_formats w bazie danych.
/// </summary>
public class FileFormatConfiguration : IEntityTypeConfiguration<FileFormat>
{
    /// <summary>
    /// Definiuje kolumny, unikalne rozszerzenie pliku oraz warunek dodatniego maksymalnego rozmiaru.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji FileFormat w EF Core.</param>
    public void Configure(EntityTypeBuilder<FileFormat> builder)
    {
        builder.ToTable("file_formats", t =>
            t.HasCheckConstraint("ffm_max_size_mb_ck", "max_size_mb > 0"));

        builder.HasKey(ff => ff.Id)
            .HasName("ffm_id_pk");

        builder.Property(ff => ff.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(ff => ff.Extension)
            .HasColumnName("extension")
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(ff => ff.MaxSizeMb)
            .HasColumnName("max_size_mb")
            .IsRequired();

        builder.HasIndex(ff => ff.Extension)
            .IsUnique()
            .HasDatabaseName("ffm_extension_uk");
    }
}
