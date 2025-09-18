using AprendiendoLenguajes.Domain.Abstractions;

namespace AprendiendoLenguajes.Domain.Events;

/// <summary>
/// Evento que se dispara cuando se crea un nuevo usuario.
/// Al implementar IDomainEvent, automáticamente implementa INotification de MediatR.
/// </summary>
public sealed record UserCreatedEvent(
    Guid UserId,
    string Email,
    string FirstName,
    string LastName
) : DomainEvent;