using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.DataAccess.Configurations.Events;

/// <summary>
/// Konfiguracja mapowania encji PresentationSlot na tabelę presentation_slots w bazie danych.
/// </summary>
public class PresentationSlotConfiguration : IEntityTypeConfiguration<PresentationSlot>
{
    /// <summary>
    /// Definiuje kolumny, warunek kolejności godzin oraz relacje z harmonogramem, salą i zespołem.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji PresentationSlot w EF Core.</param>
    public void Configure(EntityTypeBuilder<PresentationSlot> builder)
    {
        builder.ToTable("presentation_slots", t =>
            t.HasCheckConstraint("psl_times_ck", "end_time > start_time"));

        builder.HasKey(ps => ps.Id)
            .HasName("psl_id_pk");

        builder.Property(ps => ps.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(ps => ps.ScheduleId)
            .HasColumnName("schedule_id")
            .IsRequired();

        builder.Property(ps => ps.RoomId)
            .HasColumnName("room_id")
            .IsRequired();

        builder.Property(ps => ps.TeamId)
            .HasColumnName("team_id")
            .IsRequired(false);

        builder.Property(ps => ps.StartTime)
            .HasColumnName("start_time")
            .IsRequired();

        builder.Property(ps => ps.EndTime)
            .HasColumnName("end_time")
            .IsRequired();

        builder.HasIndex(ps => ps.TeamId)
            .IsUnique()
            .HasDatabaseName("psl_team_id_uk");

        builder.HasIndex(ps => ps.ScheduleId)
            .HasDatabaseName("idx_presentation_slots_schedule_id");

        builder.HasOne(ps => ps.Schedule)
            .WithMany(s => s.PresentationSlots)
            .HasForeignKey(ps => ps.ScheduleId)
            .HasConstraintName("psl_schedule_id_fk")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ps => ps.Room)
            .WithMany(r => r.PresentationSlots)
            .HasForeignKey(ps => ps.RoomId)
            .HasConstraintName("psl_room_id_fk")
            .OnDelete(DeleteBehavior.Restrict);

        // Usunięcie zespołu zwalnia termin pokazu zamiast usuwać cały slot z harmonogramu
        builder.HasOne(ps => ps.Team)
            .WithOne(t => t.PresentationSlot)
            .HasForeignKey<PresentationSlot>(ps => ps.TeamId)
            .HasConstraintName("psl_team_id_fk")
            .OnDelete(DeleteBehavior.SetNull);
    }
}
