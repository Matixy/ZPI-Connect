using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Users;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.DataAccess.Configurations.Users;

/// <summary>
/// Konfiguracja mapowania encji User na tabelę users w bazie danych.
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    /// <summary>
    /// Definiuje kolumny, klucz główny oraz unikalny adres e-mail dla tabeli users.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji User w EF Core.</param>
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(u => u.Id)
            .HasName("usr_id_pk");

        builder.Property(u => u.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(u => u.FirstName)
            .HasColumnName("first_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(u => u.LastName)
            .HasColumnName("last_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(u => u.Email)
            .HasColumnName("email")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(u => u.InterfaceLanguage)
            .HasColumnName("interface_language")
            .HasColumnType("interface_language")
            .HasDefaultValue(InterfaceLanguage.Polish)
            .IsRequired();

        builder.HasIndex(u => u.Email)
            .IsUnique()
            .HasDatabaseName("usr_email_uk");
    }
}
