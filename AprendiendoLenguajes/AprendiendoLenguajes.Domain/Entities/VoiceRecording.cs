namespace AprendiendoLenguajes.Domain.Entities;

public class VoiceRecording
{
    public Guid Id { get; set; }
    public string AudioFileUrl { get; set; } = string.Empty;
    public string TranscribedText { get; set; } = string.Empty;
    public decimal AccuracyScore { get; set; }
    public decimal PronunciationScore { get; set; }
    public string FeedbackJson { get; set; } = string.Empty; // JSON con detalles del feedback
    public DateTime RecordedAt { get; set; }
    public bool IsProcessed { get; set; }

    // Relaciones
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = null!;
    
    public Guid ExerciseId { get; set; }
    public virtual Exercise Exercise { get; set; } = null!;
}