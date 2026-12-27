using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.DataAccess.Configurations.Events;

/// <summary>
/// Konfiguracja mapowania encji EvaluationCommittee na tabelę evaluation_committees w bazie danych.
/// </summary>
public class EvaluationCommitteeConfiguration : IEntityTypeConfiguration<EvaluationCommittee>
{
    /// <summary>
    /// Definiuje kolumny, relację jeden do jednego z edycją ZPI oraz powiązanie z przewodniczącym komisji.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji EvaluationCommittee w EF Core.</param>
    public void Configure(EntityTypeBuilder<EvaluationCommittee> builder)
    {
        builder.ToTable("evaluation_committees");

        builder.HasKey(ec => ec.Id)
            .HasName("ecm_id_pk");

        builder.Property(ec => ec.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(ec => ec.EditionId)
            .HasColumnName("edition_id")
            .IsRequired();

        builder.Property(ec => ec.ChairId)
            .HasColumnName("chair_id")
            .IsRequired();

        builder.HasIndex(ec => ec.EditionId)
            .IsUnique()
            .HasDatabaseName("ecm_edition_id_uk");

        builder.HasOne(ec => ec.Edition)
            .WithOne(e => e.EvaluationCommittee)
            .HasForeignKey<EvaluationCommittee>(ec => ec.EditionId)
            .HasConstraintName("ecm_edition_id_fk")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ec => ec.Chair)
            .WithMany()
            .HasForeignKey(ec => ec.ChairId)
            .HasConstraintName("ecm_chair_id_fk")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
