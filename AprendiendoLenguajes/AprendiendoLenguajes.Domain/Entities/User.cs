namespace AprendiendoLenguajes.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string NativeLanguageCode { get; set; } = string.Empty;
    public string ProfileImageUrl { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime LastLoginAt { get; set; }
    public bool IsActive { get; set; }

    // Navegación
    public virtual ICollection<UserLanguage> UserLanguages { get; set; } = new List<UserLanguage>();
    public virtual ICollection<UserProgress> UserProgresses { get; set; } = new List<UserProgress>();
    public virtual ICollection<VoiceRecording> VoiceRecordings { get; set; } = new List<VoiceRecording>();
}