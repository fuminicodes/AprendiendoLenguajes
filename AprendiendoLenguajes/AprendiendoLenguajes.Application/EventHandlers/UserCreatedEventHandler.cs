using AprendiendoLenguajes.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AprendiendoLenguajes.Application.EventHandlers;

/// <summary>
/// Handler para el evento UserCreatedEvent.
/// Se ejecuta automáticamente cuando se publica el evento a través de MediatR.
/// </summary>
public class UserCreatedEventHandler : INotificationHandler<UserCreatedEvent>
{
    private readonly ILogger<UserCreatedEventHandler> _logger;

    public UserCreatedEventHandler(ILogger<UserCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Maneja el evento de usuario creado
    /// </summary>
    /// <param name="notification">El evento UserCreatedEvent</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    public async Task Handle(UserCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Nuevo usuario creado: {UserId} - {Email} - {FirstName} {LastName}",
            notification.UserId,
            notification.Email,
            notification.FirstName,
            notification.LastName);

        // Aquí puedes agregar lógica adicional como:
        // - Enviar email de bienvenida
        // - Crear perfil inicial del usuario
        // - Registrar métricas
        // - Integrar con servicios externos

        await Task.CompletedTask;
    }
}