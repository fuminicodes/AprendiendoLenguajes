using MediatR;

namespace AprendiendoLenguajes.Domain.Abstractions;

/// <summary>
/// Representa un evento de dominio que puede ser disparado por una entidad.
/// Implementa INotification de MediatR para permitir el patrón de notificaciones.
/// </summary>
public interface IDomainEvent : INotification
{
    /// <summary>
    /// Identificador único del evento
    /// </summary>
    Guid Id { get; }
    
    /// <summary>
    /// Fecha y hora en que ocurrió el evento
    /// </summary>
    DateTime OccurredOn { get; }
}