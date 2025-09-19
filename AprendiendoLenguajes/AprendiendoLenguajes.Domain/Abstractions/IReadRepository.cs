using System.Data;

namespace AprendiendoLenguajes.Domain.Abstractions;

/// <summary>
/// Interfaz base para repositorios de solo lectura usando Dapper
/// </summary>
/// <typeparam name="T">Tipo de entidad</typeparam>
public interface IReadRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> QueryAsync(string sql, object? parameters = null, CancellationToken cancellationToken = default);
    Task<T?> QuerySingleOrDefaultAsync(string sql, object? parameters = null, CancellationToken cancellationToken = default);
}