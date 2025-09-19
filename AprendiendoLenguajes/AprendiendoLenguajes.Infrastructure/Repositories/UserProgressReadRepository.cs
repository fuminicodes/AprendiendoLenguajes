using Microsoft.Extensions.Configuration;
using AprendiendoLenguajes.Application.DTOs;
using AprendiendoLenguajes.Domain.Abstractions;
using Dapper;
using System.Data;
using Npgsql;

namespace AprendiendoLenguajes.Infrastructure.Repositories;

public interface IUserProgressReadRepository
{
    Task<IEnumerable<UserProgressDto>> GetUserProgressByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<UserProgressDto>> GetCourseProgressByUserIdAsync(Guid userId, Guid courseId, CancellationToken cancellationToken = default);
    Task<IEnumerable<CourseWithProgressDto>> GetCoursesWithProgressByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}

public class UserProgressReadRepository : IUserProgressReadRepository
{
    private readonly string _connectionString;

    public UserProgressReadRepository(IConfiguration configuration)
    {
        _connectionString = configuration["ConnectionStrings__DefaultConnection"] 
            ?? configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    private async Task<IDbConnection> GetConnectionAsync()
    {
        var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();
        return connection;
    }

    public async Task<IEnumerable<UserProgressDto>> GetUserProgressByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        using var connection = await GetConnectionAsync();
        var sql = """
            SELECT 
                up."UserId",
                u."Email" as UserEmail,
                u."FirstName" as UserFirstName,
                u."LastName" as UserLastName,
                up."CourseId",
                c."Title" as CourseTitle,
                up."LessonId",
                l."Title" as LessonTitle,
                up."IsCompleted",
                up."TotalPoints",
                up."CompletionPercentage",
                up."LastAccessedAt"
            FROM "UserProgresses" up
            INNER JOIN "Users" u ON up."UserId" = u."Id"
            LEFT JOIN "Courses" c ON up."CourseId" = c."Id"
            LEFT JOIN "Lessons" l ON up."LessonId" = l."Id"
            WHERE up."UserId" = @UserId
            ORDER BY up."LastAccessedAt" DESC
            """;
        return await connection.QueryAsync<UserProgressDto>(sql, new { UserId = userId });
    }

    public async Task<IEnumerable<UserProgressDto>> GetCourseProgressByUserIdAsync(Guid userId, Guid courseId, CancellationToken cancellationToken = default)
    {
        using var connection = await GetConnectionAsync();
        var sql = """
            SELECT 
                up."UserId",
                u."Email" as UserEmail,
                u."FirstName" as UserFirstName,
                u."LastName" as UserLastName,
                up."CourseId",
                c."Title" as CourseTitle,
                up."LessonId",
                l."Title" as LessonTitle,
                up."IsCompleted",
                up."TotalPoints",
                up."CompletionPercentage",
                up."LastAccessedAt"
            FROM "UserProgresses" up
            INNER JOIN "Users" u ON up."UserId" = u."Id"
            INNER JOIN "Courses" c ON up."CourseId" = c."Id"
            LEFT JOIN "Lessons" l ON up."LessonId" = l."Id"
            WHERE up."UserId" = @UserId AND up."CourseId" = @CourseId
            ORDER BY l."SortOrder", up."LastAccessedAt" DESC
            """;
        return await connection.QueryAsync<UserProgressDto>(sql, new { UserId = userId, CourseId = courseId });
    }

    public async Task<IEnumerable<CourseWithProgressDto>> GetCoursesWithProgressByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        using var connection = await GetConnectionAsync();
        var sql = """
            SELECT 
                c."Id",
                c."Title",
                c."Description",
                c."ImageUrl",
                c."DifficultyLevel",
                c."SortOrder",
                c."IsPublished",
                l."Code" as LanguageCode,
                l."Name" as LanguageName,
                up."CompletionPercentage",
                up."IsCompleted",
                up."LastAccessedAt"
            FROM "Courses" c
            INNER JOIN "Languages" l ON c."LanguageId" = l."Id"
            LEFT JOIN "UserProgresses" up ON c."Id" = up."CourseId" AND up."UserId" = @UserId
            WHERE c."IsPublished" = true AND l."IsActive" = true
            ORDER BY 
                CASE WHEN up."LastAccessedAt" IS NOT NULL THEN 0 ELSE 1 END,
                up."LastAccessedAt" DESC,
                l."Name",
                c."SortOrder"
            """;
        return await connection.QueryAsync<CourseWithProgressDto>(sql, new { UserId = userId });
    }
}