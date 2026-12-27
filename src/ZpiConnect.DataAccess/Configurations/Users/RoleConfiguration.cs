using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Users;

namespace ZpiConnect.DataAccess.Configurations.Users;

/// <summary>
/// Konfiguracja mapowania encji Role na tabelę słownikową roles w bazie danych.
/// </summary>
public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    /// <summary>
    /// Definiuje kolumny, klucz główny oraz unikalną nazwę roli dla tabeli roles.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji Role w EF Core.</param>
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("roles");

        builder.HasKey(r => r.Id)
            .HasName("rol_id_pk");

        builder.Property(r => r.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(r => r.Name)
            .HasColumnName("name")
            .HasMaxLength(64)
            .IsRequired();

        builder.HasIndex(r => r.Name)
            .IsUnique()
            .HasDatabaseName("rol_name_uk");
    }
}
