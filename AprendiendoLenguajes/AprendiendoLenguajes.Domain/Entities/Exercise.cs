using AprendiendoLenguajes.Domain.Enums;

namespace AprendiendoLenguajes.Domain.Entities;

public class Exercise
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public string ExpectedAnswer { get; set; } = string.Empty;
    public string AudioPromptUrl { get; set; } = string.Empty;
    public ExerciseType Type { get; set; }
    public int SortOrder { get; set; }
    public int Points { get; set; }

    // Relaciones
    public Guid LessonId { get; set; }
    public virtual Lesson Lesson { get; set; } = null!;

    // Navegación
    public virtual ICollection<VoiceRecording> VoiceRecordings { get; set; } = new List<VoiceRecording>();
}