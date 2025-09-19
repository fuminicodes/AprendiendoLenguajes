using AprendiendoLenguajes.Domain.Abstractions;
using AprendiendoLenguajes.Domain.Entities;
using AprendiendoLenguajes.Infrastructure.Data;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace AprendiendoLenguajes.Infrastructure.Repositories;

public class CourseReadRepository : ReadRepository<Course>, ICourseReadRepository
{
    public CourseReadRepository(IDbConnectionFactory configuration) : base(configuration, "Courses")
    {
    }

    public async Task<IEnumerable<Course>> GetByLanguageIdAsync(Guid languageId, CancellationToken cancellationToken = default)
    {
        using var connection = await GetConnectionAsync();
        var sql = """
            SELECT c.*, l."Code" as LanguageCode, l."Name" as LanguageName
            FROM "Courses" c
            INNER JOIN "Languages" l ON c."LanguageId" = l."Id"
            WHERE c."LanguageId" = @LanguageId
            ORDER BY c."SortOrder"
            """;
        return await connection.QueryAsync<Course, Language, Course>(sql,
            (course, language) =>
            {
                course.Language = language;
                return course;
            },
            new { LanguageId = languageId },
            splitOn: "LanguageCode");
    }

    public async Task<IEnumerable<Course>> GetPublishedCoursesAsync(CancellationToken cancellationToken = default)
    {
        using var connection = await GetConnectionAsync();
        var sql = """
            SELECT c.*, l."Code" as LanguageCode, l."Name" as LanguageName
            FROM "Courses" c
            INNER JOIN "Languages" l ON c."LanguageId" = l."Id"
            WHERE c."IsPublished" = true AND l."IsActive" = true
            ORDER BY l."Name", c."SortOrder"
            """;
        return await connection.QueryAsync<Course, Language, Course>(sql,
            (course, language) =>
            {
                course.Language = language;
                return course;
            },
            splitOn: "LanguageCode");
    }

    public async Task<IEnumerable<Course>> GetCoursesByUserProgressAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        using var connection = await GetConnectionAsync();
        var sql = """
            SELECT DISTINCT c.*, l."Code" as LanguageCode, l."Name" as LanguageName,
                   up."CompletionPercentage", up."IsCompleted", up."LastAccessedAt"
            FROM "Courses" c
            INNER JOIN "Languages" l ON c."LanguageId" = l."Id"
            INNER JOIN "UserProgresses" up ON c."Id" = up."CourseId"
            WHERE up."UserId" = @UserId
            ORDER BY up."LastAccessedAt" DESC, c."SortOrder"
            """;
        return await connection.QueryAsync<Course, Language, UserProgress, Course>(sql,
            (course, language, progress) =>
            {
                course.Language = language;
                // Se puede agregar información del progreso si se necesita
                return course;
            },
            new { UserId = userId },
            splitOn: "LanguageCode,CompletionPercentage");
    }
}