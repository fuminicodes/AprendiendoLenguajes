namespace AprendiendoLenguajes.Domain.Abstractions;

/// <summary>
/// Interfaz base para todas las entidades del dominio
/// </summary>
public interface IEntity
{
    /// <summary>
    /// Obtiene los eventos de dominio pendientes de ser publicados
    /// </summary>
    IReadOnlyList<IDomainEvent> DomainEvents { get; }
    
    /// <summary>
    /// Limpia los eventos de dominio después de haber sido publicados
    /// </summary>
    void ClearDomainEvents();
}