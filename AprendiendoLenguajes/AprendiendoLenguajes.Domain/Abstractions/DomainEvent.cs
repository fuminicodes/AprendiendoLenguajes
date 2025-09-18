namespace AprendiendoLenguajes.Domain.Abstractions;

/// <summary>
/// Clase base para todos los eventos de dominio.
/// Implementa IDomainEvent que a su vez implementa INotification de MediatR.
/// </summary>
public abstract record DomainEvent : IDomainEvent
{
    /// <summary>
    /// Identificador único del evento
    /// </summary>
    public Guid Id { get; } = Guid.NewGuid();
    
    /// <summary>
    /// Fecha y hora en que ocurrió el evento
    /// </summary>
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}