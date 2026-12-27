using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZpiConnect.Domain.Entities.Projects;

namespace ZpiConnect.DataAccess.Configurations.Projects;

/// <summary>
/// Konfiguracja mapowania encji Technology na tabelę słownikową technologies w bazie danych.
/// </summary>
public class TechnologyConfiguration : IEntityTypeConfiguration<Technology>
{
    /// <summary>
    /// Definiuje kolumny, klucz główny oraz unikalną nazwę technologii.
    /// </summary>
    /// <param name="builder">Narzędzie do konfiguracji encji Technology w EF Core.</param>
    public void Configure(EntityTypeBuilder<Technology> builder)
    {
        builder.ToTable("technologies");

        builder.HasKey(t => t.Id)
            .HasName("tch_id_pk");

        builder.Property(t => t.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(t => t.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(t => t.Name)
            .IsUnique()
            .HasDatabaseName("tch_name_uk");
    }
}
