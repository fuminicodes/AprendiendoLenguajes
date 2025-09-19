using Microsoft.EntityFrameworkCore;
using AprendiendoLenguajes.Domain.Abstractions;
using AprendiendoLenguajes.Domain.Entities;
using AprendiendoLenguajes.Infrastructure.Data;

namespace AprendiendoLenguajes.Infrastructure.Repositories;

public class CourseRepository : Repository<Course>, ICourseRepository
{
    public CourseRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Course>> GetByLanguageIdAsync(Guid languageId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.LanguageId == languageId)
            .OrderBy(c => c.SortOrder)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Course>> GetPublishedCoursesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.IsPublished)
            .Include(c => c.Language)
            .OrderBy(c => c.SortOrder)
            .ToListAsync(cancellationToken);
    }
}