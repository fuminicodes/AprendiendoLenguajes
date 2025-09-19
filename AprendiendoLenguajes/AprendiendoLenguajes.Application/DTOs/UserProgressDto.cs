namespace AprendiendoLenguajes.Application.DTOs;

public record UserProgressDto(
    Guid UserId,
    string UserEmail,
    string UserFirstName,
    string UserLastName,
    Guid? CourseId,
    string? CourseTitle,
    Guid? LessonId,
    string? LessonTitle,
    bool IsCompleted,
    int TotalPoints,
    int CompletionPercentage,
    DateTime LastAccessedAt
);