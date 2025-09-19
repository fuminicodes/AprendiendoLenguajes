namespace AprendiendoLenguajes.Application.Common.Exceptions;

/// <summary>
/// Excepción lanzada cuando no se encuentra un recurso solicitado
/// </summary>
public class NotFoundException : ApplicationException
{
    public override string ErrorCode => "NOT_FOUND";

    public NotFoundException() : base("El recurso solicitado no fue encontrado.")
    {
    }

    public NotFoundException(string message) : base(message)
    {
    }

    public NotFoundException(string message, Exception innerException) : base(message, innerException)
    {
    }

    public NotFoundException(string resourceName, object key) 
        : base($"El recurso '{resourceName}' con identificador '{key}' no fue encontrado.")
    {
        ResourceName = resourceName;
        Key = key;
        Details["ResourceName"] = resourceName;
        Details["Key"] = key;
    }

    public NotFoundException(Type resourceType, object key) 
        : base($"El recurso '{resourceType.Name}' con identificador '{key}' no fue encontrado.")
    {
        ResourceName = resourceType.Name;
        Key = key;
        Details["ResourceType"] = resourceType.Name;
        Details["Key"] = key;
    }

    /// <summary>
    /// Nombre del recurso que no fue encontrado
    /// </summary>
    public string? ResourceName { get; }

    /// <summary>
    /// Clave o identificador del recurso que no fue encontrado
    /// </summary>
    public object? Key { get; }

    /// <summary>
    /// Método de conveniencia para crear una excepción para un recurso específico
    /// </summary>
    public static NotFoundException For<T>(object key)
    {
        return new NotFoundException(typeof(T), key);
    }

    /// <summary>
    /// Método de conveniencia para crear una excepción con un mensaje personalizado
    /// </summary>
    public static NotFoundException WithMessage(string message)
    {
        return new NotFoundException(message);
    }
}