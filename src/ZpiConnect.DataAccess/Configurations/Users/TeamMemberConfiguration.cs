using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Users;

namespace ZpiConnect.DataAccess.Configurations.Users;

/// <summary>
/// Konfiguracja mapowania encji TeamMember na tabelę team_members z danymi studentów w zespołach.
/// </summary>
public class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
{
    /// <summary>
    /// Definiuje współdzielony klucz główny z user_roles, relację z zespołem oraz unikalny numer indeksu.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji TeamMember w EF Core.</param>
    public void Configure(EntityTypeBuilder<TeamMember> builder)
    {
        builder.ToTable("team_members");

        // Współdzielony klucz główny z tabelą user_roles (relacja 1:0..1)
        builder.HasKey(tm => tm.UserRoleId)
            .HasName("tmb_user_role_id_pk");

        builder.Property(tm => tm.UserRoleId)
            .HasColumnName("user_role_id");

        builder.Property(tm => tm.TeamId)
            .HasColumnName("team_id")
            .IsRequired();

        builder.Property(tm => tm.StudentIndex)
            .HasColumnName("student_index")
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(tm => tm.StudentIndex)
            .IsUnique()
            .HasDatabaseName("tmb_student_index_uk");

        builder.HasIndex(tm => tm.TeamId)
            .HasDatabaseName("idx_team_members_team_id");

        builder.HasOne(tm => tm.UserRole)
            .WithOne(ur => ur.TeamMember)
            .HasForeignKey<TeamMember>(tm => tm.UserRoleId)
            .HasConstraintName("tmb_user_role_id_fk")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(tm => tm.Team)
            .WithMany(t => t.Members)
            .HasForeignKey(tm => tm.TeamId)
            .HasConstraintName("tmb_team_id_fk")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
