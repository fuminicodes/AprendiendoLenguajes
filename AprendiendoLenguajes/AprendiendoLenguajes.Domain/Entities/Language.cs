namespace AprendiendoLenguajes.Domain.Entities;

public class Language
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty; // "es", "en", "fr", etc.
    public string Name { get; set; } = string.Empty;
    public string NativeName { get; set; } = string.Empty;
    public string FlagImageUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    // Navegación
    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    public virtual ICollection<UserLanguage> UserLanguages { get; set; } = new List<UserLanguage>();
}