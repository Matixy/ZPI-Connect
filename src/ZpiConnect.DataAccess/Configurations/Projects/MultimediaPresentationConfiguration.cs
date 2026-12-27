using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Projects;

namespace ZpiConnect.DataAccess.Configurations.Projects;

/// <summary>
/// Konfiguracja mapowania encji MultimediaPresentation na tabelę multimedia_presentations w bazie danych.
/// </summary>
public class MultimediaPresentationConfiguration : IEntityTypeConfiguration<MultimediaPresentation>
{
    /// <summary>
    /// Mapuje tabelę potomną TPT dla prezentacji multimedialnej wraz z flagą zgody na udostępnienie.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji MultimediaPresentation w EF Core.</param>
    public void Configure(EntityTypeBuilder<MultimediaPresentation> builder)
    {
        builder.ToTable("multimedia_presentations", tb =>
        {
            tb.Property(p => p.Id).HasColumnName("material_id");
        });

        builder.Property(p => p.ShareConsent)
            .HasColumnName("share_consent")
            .HasDefaultValue(false)
            .IsRequired();
    }
}
