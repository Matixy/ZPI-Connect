using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.DataAccess.Configurations.Events;

/// <summary>
/// Konfiguracja mapowania encji CommitteeMember na tabelę łączącą committee_members w bazie danych.
/// </summary>
public class CommitteeMemberConfiguration : IEntityTypeConfiguration<CommitteeMember>
{
    /// <summary>
    /// Definiuje klucz złożony oraz relacje między komisją oceniającą a rolą członka komisji.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji CommitteeMember w EF Core.</param>
    public void Configure(EntityTypeBuilder<CommitteeMember> builder)
    {
        builder.ToTable("committee_members");

        builder.HasKey(cm => new { cm.CommitteeId, cm.CommissionMemberId })
            .HasName("cmm_pk");

        builder.Property(cm => cm.CommitteeId)
            .HasColumnName("committee_id");

        builder.Property(cm => cm.CommissionMemberId)
            .HasColumnName("commission_member_id");

        builder.HasOne(cm => cm.Committee)
            .WithMany(c => c.CommitteeMembers)
            .HasForeignKey(cm => cm.CommitteeId)
            .HasConstraintName("cmm_committee_id_fk")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cm => cm.CommissionMember)
            .WithMany()
            .HasForeignKey(cm => cm.CommissionMemberId)
            .HasConstraintName("cmm_member_id_fk")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
