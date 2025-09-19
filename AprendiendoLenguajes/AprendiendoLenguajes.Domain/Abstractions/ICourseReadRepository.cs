using AprendiendoLenguajes.Domain.Entities;

namespace AprendiendoLenguajes.Domain.Abstractions;

public interface ICourseReadRepository : IReadRepository<Course>
{
    Task<IEnumerable<Course>> GetByLanguageIdAsync(Guid languageId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Course>> GetPublishedCoursesAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Course>> GetCoursesByUserProgressAsync(Guid userId, CancellationToken cancellationToken = default);
}