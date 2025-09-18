using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AprendiendoLenguajes.Domain.Entities;

namespace AprendiendoLenguajes.Infrastructure.Configurations;

public class VoiceRecordingConfiguration : IEntityTypeConfiguration<VoiceRecording>
{
    public void Configure(EntityTypeBuilder<VoiceRecording> builder)
    {
        builder.ToTable("VoiceRecordings");
        
        builder.HasKey(vr => vr.Id);
        
        builder.Property(vr => vr.AudioFileUrl)
            .IsRequired()
            .HasMaxLength(500);
            
        builder.Property(vr => vr.TranscribedText)
            .HasMaxLength(1000);
            
        builder.Property(vr => vr.AccuracyScore)
            .HasPrecision(5, 2);
            
        builder.Property(vr => vr.PronunciationScore)
            .HasPrecision(5, 2);
            
        builder.Property(vr => vr.FeedbackJson)
            .HasMaxLength(2000);
            
        builder.Property(vr => vr.RecordedAt)
            .IsRequired();
            
        builder.Property(vr => vr.IsProcessed)
            .IsRequired();
            
        builder.Property(vr => vr.UserId)
            .IsRequired();
            
        builder.Property(vr => vr.ExerciseId)
            .IsRequired();

        // Índices
        builder.HasIndex(vr => new { vr.UserId, vr.ExerciseId });
        builder.HasIndex(vr => vr.RecordedAt);
        builder.HasIndex(vr => vr.IsProcessed);
            
        // Relaciones
        builder.HasOne(vr => vr.User)
            .WithMany(u => u.VoiceRecordings)
            .HasForeignKey(vr => vr.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(vr => vr.Exercise)
            .WithMany(e => e.VoiceRecordings)
            .HasForeignKey(vr => vr.ExerciseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}