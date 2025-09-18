using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AprendiendoLenguajes.Domain.Entities;

namespace AprendiendoLenguajes.Infrastructure.Configurations;

public class LanguageConfiguration : IEntityTypeConfiguration<Language>
{
    public void Configure(EntityTypeBuilder<Language> builder)
    {
        builder.ToTable("Languages");
        
        builder.HasKey(l => l.Id);
        
        builder.Property(l => l.Code)
            .IsRequired()
            .HasMaxLength(5);
            
        builder.Property(l => l.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(l => l.NativeName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(l => l.FlagImageUrl)
            .HasMaxLength(500);
            
        builder.Property(l => l.IsActive)
            .IsRequired();

        // Índices
        builder.HasIndex(l => l.Code)
            .IsUnique();
            
        // Relaciones
        builder.HasMany(l => l.Courses)
            .WithOne(c => c.Language)
            .HasForeignKey(c => c.LanguageId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(l => l.UserLanguages)
            .WithOne(ul => ul.Language)
            .HasForeignKey(ul => ul.LanguageId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}