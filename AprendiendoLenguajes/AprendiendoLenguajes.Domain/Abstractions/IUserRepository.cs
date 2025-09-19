using AprendiendoLenguajes.Domain.Entities;

namespace AprendiendoLenguajes.Domain.Abstractions;

/// <summary>
/// Repositorio de escritura para Users (Commands en CQRS)
/// </summary>
public interface IUserRepository : IRepository<User>
{
    // Solo operaciones necesarias para Commands
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}