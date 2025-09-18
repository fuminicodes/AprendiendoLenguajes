namespace AprendiendoLenguajes.Domain.Entities;

public class Course
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int DifficultyLevel { get; set; } // 1: Principiante, 2: Intermedio, 3: Avanzado
    public int SortOrder { get; set; }
    public bool IsPublished { get; set; }
    public DateTime CreatedAt { get; set; }

    // Relaciones
    public Guid LanguageId { get; set; }
    public virtual Language Language { get; set; } = null!;

    // Navegación
    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    public virtual ICollection<UserProgress> UserProgresses { get; set; } = new List<UserProgress>();
}