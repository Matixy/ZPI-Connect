using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.DataAccess.Configurations.Events;

/// <summary>
/// Konfiguracja mapowania encji PresentationSlotJuryMember na tabelę presentation_slot_jury_members.
/// </summary>
public class PresentationSlotJuryMemberConfiguration : IEntityTypeConfiguration<PresentationSlotJuryMember>
{
    /// <summary>
    /// Definiuje klucz złożony oraz relacje wiele do wielu między terminem pokazu a członkami komisji.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji PresentationSlotJuryMember w EF Core.</param>
    public void Configure(EntityTypeBuilder<PresentationSlotJuryMember> builder)
    {
        builder.ToTable("presentation_slot_jury_members");

        builder.HasKey(sjm => new { sjm.SlotId, sjm.CommissionMemberId })
            .HasName("sjm_pk");

        builder.Property(sjm => sjm.SlotId)
            .HasColumnName("slot_id");

        builder.Property(sjm => sjm.CommissionMemberId)
            .HasColumnName("commission_member_id");

        builder.HasOne(sjm => sjm.Slot)
            .WithMany(s => s.JuryMembers)
            .HasForeignKey(sjm => sjm.SlotId)
            .HasConstraintName("sjm_slot_id_fk")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(sjm => sjm.CommissionMember)
            .WithMany(ur => ur.AssignedPresentationSlots)
            .HasForeignKey(sjm => sjm.CommissionMemberId)
            .HasConstraintName("sjm_member_id_fk")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
