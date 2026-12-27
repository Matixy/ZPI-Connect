using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Users;

namespace ZpiConnect.DataAccess.Configurations.Users;

/// <summary>
/// Konfiguracja mapowania encji UserRole na tabelę user_roles łączącą użytkowników z rolami.
/// </summary>
public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    /// <summary>
    /// Definiuje klucze, relacje z tabelami users i roles oraz unikalność pary użytkownik-rola.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji UserRole w EF Core.</param>
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("user_roles");

        builder.HasKey(ur => ur.Id)
            .HasName("uro_id_pk");

        builder.Property(ur => ur.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(ur => ur.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(ur => ur.RoleId)
            .HasColumnName("role_id")
            .IsRequired();

        builder.HasIndex(ur => new { ur.UserId, ur.RoleId })
            .IsUnique()
            .HasDatabaseName("uro_user_role_uk");

        builder.HasIndex(ur => ur.UserId)
            .HasDatabaseName("idx_user_roles_user_id");

        // Usunięcie użytkownika usuwa jego przypisania ról
        builder.HasOne(ur => ur.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserId)
            .HasConstraintName("uro_user_id_fk")
            .OnDelete(DeleteBehavior.Cascade);

        // Nie pozwala usunąć roli ze słownika, jeśli jest przypisana do użytkownika
        builder.HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId)
            .HasConstraintName("uro_role_id_fk")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
