namespace AprendiendoLenguajes.Application.Common.Exceptions;

/// <summary>
/// Excepción base para todas las excepciones de aplicación del dominio
/// </summary>
public abstract class ApplicationException : Exception
{
    protected ApplicationException()
    {
    }

    protected ApplicationException(string message) : base(message)
    {
    }

    protected ApplicationException(string message, Exception innerException) : base(message, innerException)
    {
    }

    /// <summary>
    /// Código de error único para identificar el tipo de excepción
    /// </summary>
    public abstract string ErrorCode { get; }

    /// <summary>
    /// Detalles adicionales del error que pueden ser útiles para debugging
    /// </summary>
    public virtual Dictionary<string, object> Details { get; } = new();
}