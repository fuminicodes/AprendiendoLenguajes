namespace AprendiendoLenguajes.Application.Common.Exceptions;

/// <summary>
/// Excepción lanzada cuando un usuario no tiene autorización para realizar una acción
/// </summary>
public class UnauthorizedException : ApplicationException
{
    public override string ErrorCode => "UNAUTHORIZED";

    public UnauthorizedException() : base("No tiene autorización para realizar esta acción.")
    {
    }

    public UnauthorizedException(string message) : base(message)
    {
    }

    public UnauthorizedException(string message, Exception innerException) : base(message, innerException)
    {
    }

    public UnauthorizedException(string userId, string action) 
        : base($"El usuario '{userId}' no tiene autorización para realizar la acción '{action}'.")
    {
        UserId = userId;
        Action = action;
        Details["UserId"] = userId;
        Details["Action"] = action;
    }

    public UnauthorizedException(string userId, string resource, string permission) 
        : base($"El usuario '{userId}' no tiene el permiso '{permission}' para el recurso '{resource}'.")
    {
        UserId = userId;
        Resource = resource;
        Permission = permission;
        Details["UserId"] = userId;
        Details["Resource"] = resource;
        Details["Permission"] = permission;
    }

    /// <summary>
    /// ID del usuario que intentó realizar la acción
    /// </summary>
    public string? UserId { get; }

    /// <summary>
    /// Acción que se intentó realizar
    /// </summary>
    public string? Action { get; }

    /// <summary>
    /// Recurso al que se intentó acceder
    /// </summary>
    public string? Resource { get; }

    /// <summary>
    /// Permiso requerido que no se tenía
    /// </summary>
    public string? Permission { get; }

    /// <summary>
    /// Método de conveniencia para crear una excepción de acceso denegado
    /// </summary>
    public static UnauthorizedException AccessDenied(string userId, string action)
    {
        return new UnauthorizedException(userId, action);
    }

    /// <summary>
    /// Método de conveniencia para crear una excepción de permiso insuficiente
    /// </summary>
    public static UnauthorizedException InsufficientPermissions(string userId, string resource, string permission)
    {
        return new UnauthorizedException(userId, resource, permission);
    }

    /// <summary>
    /// Método de conveniencia para crear una excepción de token inválido
    /// </summary>
    public static UnauthorizedException InvalidToken()
    {
        return new UnauthorizedException("El token de autenticación es inválido o ha expirado.");
    }
}