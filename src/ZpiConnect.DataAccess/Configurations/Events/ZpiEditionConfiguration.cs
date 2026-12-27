using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.DataAccess.Configurations.Events;

/// <summary>
/// Konfiguracja mapowania encji ZpiEdition na tabelę zpi_editions w bazie danych.
/// </summary>
public class ZpiEditionConfiguration : IEntityTypeConfiguration<ZpiEdition>
{
    /// <summary>
    /// Definiuje kolumny, unikalny rok akademicki oraz warunek kolejności terminów granicznych.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji ZpiEdition w EF Core.</param>
    public void Configure(EntityTypeBuilder<ZpiEdition> builder)
    {
        builder.ToTable("zpi_editions", t =>
            t.HasCheckConstraint("zed_deadlines_ck", "grades_deadline > materials_deadline"));

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(e => e.AcademicYear)
            .HasColumnName("academic_year")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(e => e.MaterialsDeadline)
            .HasColumnName("materials_deadline")
            .IsRequired();

        builder.Property(e => e.GradesDeadline)
            .HasColumnName("grades_deadline")
            .IsRequired();

        builder.HasIndex(e => e.AcademicYear)
            .IsUnique()
            .HasDatabaseName("zed_academic_year_uk");
    }
}
