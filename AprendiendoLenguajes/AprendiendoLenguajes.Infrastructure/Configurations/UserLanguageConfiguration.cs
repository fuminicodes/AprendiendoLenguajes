using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AprendiendoLenguajes.Domain.Entities;

namespace AprendiendoLenguajes.Infrastructure.Configurations;

public class UserLanguageConfiguration : IEntityTypeConfiguration<UserLanguage>
{
    public void Configure(EntityTypeBuilder<UserLanguage> builder)
    {
        builder.ToTable("UserLanguages");
        
        builder.HasKey(ul => ul.Id);
        
        builder.Property(ul => ul.ProficiencyLevel)
            .IsRequired();
            
        builder.Property(ul => ul.IsLearning)
            .IsRequired();
            
        builder.Property(ul => ul.StartedAt)
            .IsRequired();
            
        builder.Property(ul => ul.UserId)
            .IsRequired();
            
        builder.Property(ul => ul.LanguageId)
            .IsRequired();

        // Índices
        builder.HasIndex(ul => new { ul.UserId, ul.LanguageId })
            .IsUnique();
        builder.HasIndex(ul => ul.IsLearning);
            
        // Relaciones
        builder.HasOne(ul => ul.User)
            .WithMany(u => u.UserLanguages)
            .HasForeignKey(ul => ul.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(ul => ul.Language)
            .WithMany(l => l.UserLanguages)
            .HasForeignKey(ul => ul.LanguageId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}