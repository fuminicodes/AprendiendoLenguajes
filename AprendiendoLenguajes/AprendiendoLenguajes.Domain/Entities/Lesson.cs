namespace AprendiendoLenguajes.Domain.Entities;

public class Lesson
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string AudioFileUrl { get; set; } = string.Empty;
    public string TranscriptionText { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public int EstimatedDurationMinutes { get; set; }
    public bool IsPublished { get; set; }
    public DateTime CreatedAt { get; set; }

    // Relaciones
    public Guid CourseId { get; set; }
    public virtual Course Course { get; set; } = null!;

    // Navegación
    public virtual ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
    public virtual ICollection<UserProgress> UserProgresses { get; set; } = new List<UserProgress>();
}