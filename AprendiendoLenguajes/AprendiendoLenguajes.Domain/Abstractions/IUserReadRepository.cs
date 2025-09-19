using AprendiendoLenguajes.Domain.Entities;

namespace AprendiendoLenguajes.Domain.Abstractions;

public interface IUserReadRepository : IReadRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IEnumerable<User>> GetActiveUsersAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<User>> GetUsersByLanguageAsync(Guid languageId, CancellationToken cancellationToken = default);
}