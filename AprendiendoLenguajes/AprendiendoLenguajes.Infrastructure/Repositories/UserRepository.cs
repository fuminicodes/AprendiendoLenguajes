using Microsoft.EntityFrameworkCore;
using AprendiendoLenguajes.Domain.Abstractions;
using AprendiendoLenguajes.Domain.Entities;
using AprendiendoLenguajes.Infrastructure.Data;

namespace AprendiendoLenguajes.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking() // Para Commands, no necesitamos tracking
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<IEnumerable<User>> GetActiveUsersAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(u => u.IsActive)
            .ToListAsync(cancellationToken);
    }
}