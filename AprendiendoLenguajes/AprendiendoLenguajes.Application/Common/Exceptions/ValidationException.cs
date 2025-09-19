namespace AprendiendoLenguajes.Application.Common.Exceptions;

/// <summary>
/// Excepción lanzada cuando falla la validación de datos de entrada
/// </summary>
public class ValidationException : ApplicationException
{
    public override string ErrorCode => "VALIDATION_ERROR";

    public ValidationException() : base("Se han producido uno o más errores de validación.")
    {
    }

    public ValidationException(string message) : base(message)
    {
    }

    public ValidationException(string message, Exception innerException) : base(message, innerException)
    {
    }

    public ValidationException(string propertyName, string errorMessage) 
        : base($"Error de validación en '{propertyName}': {errorMessage}")
    {
        PropertyName = propertyName;
        Details["PropertyName"] = propertyName;
        Details["ValidationError"] = errorMessage;
    }

    public ValidationException(Dictionary<string, string[]> validationErrors) 
        : base("Se han producido uno o más errores de validación.")
    {
        ValidationErrors = validationErrors;
        Details["ValidationErrors"] = validationErrors;
    }

    /// <summary>
    /// Nombre de la propiedad que falló en la validación
    /// </summary>
    public string? PropertyName { get; }

    /// <summary>
    /// Diccionario de errores de validación agrupados por nombre de propiedad
    /// </summary>
    public Dictionary<string, string[]>? ValidationErrors { get; }

    /// <summary>
    /// Método de conveniencia para crear una excepción de validación con un solo error
    /// </summary>
    public static ValidationException For(string propertyName, string errorMessage)
    {
        return new ValidationException(propertyName, errorMessage);
    }

    /// <summary>
    /// Método de conveniencia para crear una excepción de validación con múltiples errores
    /// </summary>
    public static ValidationException ForMultiple(Dictionary<string, string[]> validationErrors)
    {
        return new ValidationException(validationErrors);
    }
}