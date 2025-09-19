namespace AprendiendoLenguajes.Application.Common.Exceptions;

/// <summary>
/// Excepción lanzada cuando existe un conflicto con el estado actual del recurso
/// </summary>
public class ConflictException : ApplicationException
{
    public override string ErrorCode => "CONFLICT";

    public ConflictException() : base("Existe un conflicto con el estado actual del recurso.")
    {
    }

    public ConflictException(string message) : base(message)
    {
    }

    public ConflictException(string message, Exception innerException) : base(message, innerException)
    {
    }

    public ConflictException(string resourceName, string conflictReason) 
        : base($"Conflicto en el recurso '{resourceName}': {conflictReason}")
    {
        ResourceName = resourceName;
        ConflictReason = conflictReason;
        Details["ResourceName"] = resourceName;
        Details["ConflictReason"] = conflictReason;
    }

    /// <summary>
    /// Nombre del recurso en conflicto
    /// </summary>
    public string? ResourceName { get; }

    /// <summary>
    /// Razón del conflicto
    /// </summary>
    public string? ConflictReason { get; }

    /// <summary>
    /// Método de conveniencia para crear una excepción de recurso ya existente
    /// </summary>
    public static ConflictException AlreadyExists(string resourceName, object identifier)
    {
        return new ConflictException(resourceName, $"Ya existe un recurso con el identificador '{identifier}'");
    }

    /// <summary>
    /// Método de conveniencia para crear una excepción de estado inválido
    /// </summary>
    public static ConflictException InvalidState(string resourceName, string currentState, string expectedState)
    {
        return new ConflictException(resourceName, $"El recurso está en estado '{currentState}' pero se esperaba '{expectedState}'");
    }
}