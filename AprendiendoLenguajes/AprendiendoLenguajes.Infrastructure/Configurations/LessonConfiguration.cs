using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AprendiendoLenguajes.Domain.Entities;

namespace AprendiendoLenguajes.Infrastructure.Configurations;

public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
{
    public void Configure(EntityTypeBuilder<Lesson> builder)
    {
        builder.ToTable("Lessons");
        
        builder.HasKey(l => l.Id);
        
        builder.Property(l => l.Title)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(l => l.Content)
            .IsRequired();
            
        builder.Property(l => l.AudioFileUrl)
            .HasMaxLength(500);
            
        builder.Property(l => l.TranscriptionText)
            .HasMaxLength(2000);
            
        builder.Property(l => l.SortOrder)
            .IsRequired();
            
        builder.Property(l => l.EstimatedDurationMinutes)
            .IsRequired();
            
        builder.Property(l => l.IsPublished)
            .IsRequired();
            
        builder.Property(l => l.CreatedAt)
            .IsRequired();
            
        builder.Property(l => l.CourseId)
            .IsRequired();

        // Índices
        builder.HasIndex(l => new { l.CourseId, l.SortOrder });
        builder.HasIndex(l => l.IsPublished);
            
        // Relaciones
        builder.HasOne(l => l.Course)
            .WithMany(c => c.Lessons)
            .HasForeignKey(l => l.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(l => l.Exercises)
            .WithOne(e => e.Lesson)
            .HasForeignKey(e => e.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(l => l.UserProgresses)
            .WithOne(up => up.Lesson)
            .HasForeignKey(up => up.LessonId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}