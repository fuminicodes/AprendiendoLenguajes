using AprendiendoLenguajes.Domain.Entities;

namespace AprendiendoLenguajes.Domain.Abstractions;

public interface ICourseRepository : IRepository<Course>
{
    Task<IEnumerable<Course>> GetByLanguageIdAsync(Guid languageId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Course>> GetPublishedCoursesAsync(CancellationToken cancellationToken = default);
}