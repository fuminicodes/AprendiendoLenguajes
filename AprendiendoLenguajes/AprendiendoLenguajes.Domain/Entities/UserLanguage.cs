namespace AprendiendoLenguajes.Domain.Entities;

public class UserLanguage
{
    public Guid Id { get; set; }
    public int ProficiencyLevel { get; set; } // 1-10
    public bool IsLearning { get; set; }
    public DateTime StartedAt { get; set; }

    // Relaciones
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = null!;
    
    public Guid LanguageId { get; set; }
    public virtual Language Language { get; set; } = null!;
}