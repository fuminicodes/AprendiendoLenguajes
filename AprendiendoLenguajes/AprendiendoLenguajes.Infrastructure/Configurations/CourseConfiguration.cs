using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AprendiendoLenguajes.Domain.Entities;

namespace AprendiendoLenguajes.Infrastructure.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("Courses");
        
        builder.HasKey(c => c.Id);
        
        builder.Property(c => c.Title)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(c => c.Description)
            .IsRequired()
            .HasMaxLength(1000);
            
        builder.Property(c => c.ImageUrl)
            .HasMaxLength(500);
            
        builder.Property(c => c.DifficultyLevel)
            .IsRequired();
            
        builder.Property(c => c.SortOrder)
            .IsRequired();
            
        builder.Property(c => c.IsPublished)
            .IsRequired();
            
        builder.Property(c => c.CreatedAt)
            .IsRequired();
            
        builder.Property(c => c.LanguageId)
            .IsRequired();

        // Índices
        builder.HasIndex(c => new { c.LanguageId, c.SortOrder });
        builder.HasIndex(c => c.IsPublished);
            
        // Relaciones
        builder.HasOne(c => c.Language)
            .WithMany(l => l.Courses)
            .HasForeignKey(c => c.LanguageId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(c => c.Lessons)
            .WithOne(l => l.Course)
            .HasForeignKey(l => l.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(c => c.UserProgresses)
            .WithOne(up => up.Course)
            .HasForeignKey(up => up.CourseId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}