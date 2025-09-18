using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AprendiendoLenguajes.Domain.Entities;

namespace AprendiendoLenguajes.Infrastructure.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        
        builder.HasKey(u => u.Id);
        
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(u => u.NativeLanguageCode)
            .IsRequired()
            .HasMaxLength(5);
            
        builder.Property(u => u.ProfileImageUrl)
            .HasMaxLength(500);
            
        builder.Property(u => u.CreatedAt)
            .IsRequired();
            
        builder.Property(u => u.LastLoginAt)
            .IsRequired();
            
        builder.Property(u => u.IsActive)
            .IsRequired();

        // Índices
        builder.HasIndex(u => u.Email)
            .IsUnique();
            
        // Relaciones
        builder.HasMany(u => u.UserLanguages)
            .WithOne(ul => ul.User)
            .HasForeignKey(ul => ul.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(u => u.UserProgresses)
            .WithOne(up => up.User)
            .HasForeignKey(up => up.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(u => u.VoiceRecordings)
            .WithOne(vr => vr.User)
            .HasForeignKey(vr => vr.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}