using Microsoft.Extensions.Configuration;
using AprendiendoLenguajes.Domain.Abstractions;
using AprendiendoLenguajes.Domain.Entities;
using Dapper;
using AprendiendoLenguajes.Infrastructure.Data;

namespace AprendiendoLenguajes.Infrastructure.Repositories;

public class UserReadRepository : ReadRepository<User>, IUserReadRepository
{
    public UserReadRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory, "Users")
    {
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        using var connection = await GetConnectionAsync();
        var sql = """
            SELECT * FROM "Users" 
            WHERE "Email" = @Email
            """;
        return await connection.QuerySingleOrDefaultAsync<User>(sql, new { Email = email });
    }

    public async Task<IEnumerable<User>> GetActiveUsersAsync(CancellationToken cancellationToken = default)
    {
        using var connection = await GetConnectionAsync();
        var sql = """
            SELECT * FROM "Users" 
            WHERE "IsActive" = true
            ORDER BY "LastLoginAt" DESC
            """;
        return await connection.QueryAsync<User>(sql);
    }

    public async Task<IEnumerable<User>> GetUsersByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default)
    {
        using var connection = await GetConnectionAsync();
        var sql = """
            SELECT DISTINCT u.* 
            FROM "Users" u
            INNER JOIN "UserLanguages" ul ON u."Id" = ul."UserId"
            WHERE ul."LanguageId" = @LanguageId 
                AND ul."IsLearning" = true
                AND u."IsActive" = true
            ORDER BY u."LastLoginAt" DESC
            """;
        return await connection.QueryAsync<User>(sql, new { LanguageId = languageId });
    }
}