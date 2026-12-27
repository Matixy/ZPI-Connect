using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.DataAccess.Configurations.Events;

/// <summary>
/// Konfiguracja mapowania encji PresentationRoom na tabelę presentation_rooms w bazie danych.
/// </summary>
public class PresentationRoomConfiguration : IEntityTypeConfiguration<PresentationRoom>
{
    /// <summary>
    /// Definiuje kolumny oraz unikalność pary budynek i numer sali.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji PresentationRoom w EF Core.</param>
    public void Configure(EntityTypeBuilder<PresentationRoom> builder)
    {
        builder.ToTable("presentation_rooms");

        builder.HasKey(pr => pr.Id)
            .HasName("prm_id_pk");

        builder.Property(pr => pr.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(pr => pr.Building)
            .HasColumnName("building")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(pr => pr.RoomNumber)
            .HasColumnName("room_number")
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(pr => new { pr.Building, pr.RoomNumber })
            .IsUnique()
            .HasDatabaseName("prm_building_room_uk");
    }
}
