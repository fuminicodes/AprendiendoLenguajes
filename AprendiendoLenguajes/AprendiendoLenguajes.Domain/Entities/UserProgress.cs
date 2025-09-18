namespace AprendiendoLenguajes.Domain.Entities;

public class UserProgress
{
    public Guid Id { get; set; }
    public bool IsCompleted { get; set; }
    public int TotalPoints { get; set; }
    public int CompletionPercentage { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime LastAccessedAt { get; set; }

    // Relaciones
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = null!;
    
    public Guid? CourseId { get; set; }
    public virtual Course? Course { get; set; }
    
    public Guid? LessonId { get; set; }
    public virtual Lesson? Lesson { get; set; }
}