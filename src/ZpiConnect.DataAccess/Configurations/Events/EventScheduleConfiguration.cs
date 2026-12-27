using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.DataAccess.Configurations.Events;

/// <summary>
/// Konfiguracja mapowania encji EventSchedule na tabelę event_schedules w bazie danych.
/// </summary>
public class EventScheduleConfiguration : IEntityTypeConfiguration<EventSchedule>
{
    /// <summary>
    /// Definiuje kolumny, status publikacji oraz relację jeden do jednego z edycją ZPI.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji EventSchedule w EF Core.</param>
    public void Configure(EntityTypeBuilder<EventSchedule> builder)
    {
        builder.ToTable("event_schedules");

        builder.HasKey(es => es.Id)
            .HasName("esc_id_pk");

        builder.Property(es => es.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(es => es.EditionId)
            .HasColumnName("edition_id")
            .IsRequired();

        builder.Property(es => es.IsPublished)
            .HasColumnName("is_published")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(es => es.PublishedAt)
            .HasColumnName("published_at")
            .IsRequired(false);

        builder.HasIndex(es => es.EditionId)
            .IsUnique()
            .HasDatabaseName("esc_edition_id_uk");

        builder.HasOne(es => es.Edition)
            .WithOne(e => e.EventSchedule)
            .HasForeignKey<EventSchedule>(es => es.EditionId)
            .HasConstraintName("esc_edition_id_fk")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
