namespace AprendiendoLenguajes.Application.DTOs;

public record CourseWithProgressDto(
    Guid Id,
    string Title,
    string Description,
    string ImageUrl,
    int DifficultyLevel,
    int SortOrder,
    bool IsPublished,
    string LanguageCode,
    string LanguageName,
    int? CompletionPercentage,
    bool? IsCompleted,
    DateTime? LastAccessedAt
);