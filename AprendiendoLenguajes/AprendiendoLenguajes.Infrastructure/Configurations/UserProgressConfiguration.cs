using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AprendiendoLenguajes.Domain.Entities;

namespace AprendiendoLenguajes.Infrastructure.Configurations;

public class UserProgressConfiguration : IEntityTypeConfiguration<UserProgress>
{
    public void Configure(EntityTypeBuilder<UserProgress> builder)
    {
        builder.ToTable("UserProgresses");
        
        builder.HasKey(up => up.Id);
        
        builder.Property(up => up.IsCompleted)
            .IsRequired();
            
        builder.Property(up => up.TotalPoints)
            .IsRequired();
            
        builder.Property(up => up.CompletionPercentage)
            .IsRequired();
            
        builder.Property(up => up.StartedAt)
            .IsRequired();
            
        builder.Property(up => up.CompletedAt);
            
        builder.Property(up => up.LastAccessedAt)
            .IsRequired();
            
        builder.Property(up => up.UserId)
            .IsRequired();

        // Índices
        builder.HasIndex(up => new { up.UserId, up.CourseId });
        builder.HasIndex(up => new { up.UserId, up.LessonId });
        builder.HasIndex(up => up.IsCompleted);
        builder.HasIndex(up => up.LastAccessedAt);
            
        // Relaciones
        builder.HasOne(up => up.User)
            .WithMany(u => u.UserProgresses)
            .HasForeignKey(up => up.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(up => up.Course)
            .WithMany(c => c.UserProgresses)
            .HasForeignKey(up => up.CourseId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(up => up.Lesson)
            .WithMany(l => l.UserProgresses)
            .HasForeignKey(up => up.LessonId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}