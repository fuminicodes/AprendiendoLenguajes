using System.Data;
using Dapper;
using Npgsql;
using Microsoft.Extensions.Configuration;
using AprendiendoLenguajes.Domain.Abstractions;

namespace AprendiendoLenguajes.Infrastructure.Repositories;

/// <summary>
/// Implementación base del repositorio de solo lectura usando Dapper
/// </summary>
/// <typeparam name="T">Tipo de entidad</typeparam>
public abstract class ReadRepository<T> : IReadRepository<T> where T : class
{
    private readonly string _connectionString;
    protected readonly string TableName;

    protected ReadRepository(IConfiguration configuration, string tableName)
    {
        _connectionString = configuration["ConnectionStrings__DefaultConnection"] 
            ?? configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        TableName = tableName;
    }

    protected async Task<IDbConnection> GetConnectionAsync()
    {
        var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();
        return connection;
    }

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var connection = await GetConnectionAsync();
        var sql = $"SELECT * FROM \"{TableName}\" WHERE \"Id\" = @Id";
        return await connection.QuerySingleOrDefaultAsync<T>(sql, new { Id = id });
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var connection = await GetConnectionAsync();
        var sql = $"SELECT * FROM \"{TableName}\"";
        return await connection.QueryAsync<T>(sql);
    }

    public virtual async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var connection = await GetConnectionAsync();
        var sql = $"SELECT COUNT(1) FROM \"{TableName}\" WHERE \"Id\" = @Id";
        var count = await connection.QuerySingleAsync<int>(sql, new { Id = id });
        return count > 0;
    }

    public virtual async Task<IEnumerable<T>> QueryAsync(string sql, object? parameters = null, CancellationToken cancellationToken = default)
    {
        using var connection = await GetConnectionAsync();
        return await connection.QueryAsync<T>(sql, parameters);
    }

    public virtual async Task<T?> QuerySingleOrDefaultAsync(string sql, object? parameters = null, CancellationToken cancellationToken = default)
    {
        using var connection = await GetConnectionAsync();
        return await connection.QuerySingleOrDefaultAsync<T>(sql, parameters);
    }
}