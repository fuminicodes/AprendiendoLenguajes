using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AprendiendoLenguajes.Domain.Entities;

namespace AprendiendoLenguajes.Infrastructure.Configurations;

public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
{
    public void Configure(EntityTypeBuilder<Exercise> builder)
    {
        builder.ToTable("Exercises");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(e => e.Question)
            .IsRequired()
            .HasMaxLength(1000);
            
        builder.Property(e => e.ExpectedAnswer)
            .IsRequired()
            .HasMaxLength(500);
            
        builder.Property(e => e.AudioPromptUrl)
            .HasMaxLength(500);
            
        builder.Property(e => e.Type)
            .IsRequired()
            .HasConversion<int>();
            
        builder.Property(e => e.SortOrder)
            .IsRequired();
            
        builder.Property(e => e.Points)
            .IsRequired();
            
        builder.Property(e => e.LessonId)
            .IsRequired();

        // Índices
        builder.HasIndex(e => new { e.LessonId, e.SortOrder });
        builder.HasIndex(e => e.Type);
            
        // Relaciones
        builder.HasOne(e => e.Lesson)
            .WithMany(l => l.Exercises)
            .HasForeignKey(e => e.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(e => e.VoiceRecordings)
            .WithOne(vr => vr.Exercise)
            .HasForeignKey(vr => vr.ExerciseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}