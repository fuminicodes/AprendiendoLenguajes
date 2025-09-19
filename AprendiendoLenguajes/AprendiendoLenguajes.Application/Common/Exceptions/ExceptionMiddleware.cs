using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.Functions.Worker.Middleware;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace AprendiendoLenguajes.Application.Common.Exceptions;

public class ExceptionMiddleware : IFunctionsWorkerMiddleware
{
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(ILogger<ExceptionMiddleware> logger)
    {
        _logger = logger;
    }

    public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en la función {FunctionName}: {ErrorMessage}", 
                context.FunctionDefinition.Name, ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(FunctionContext context, Exception exception)
    {
        var response = context.GetHttpResponseData();
        
        var (statusCode, errorResponse) = exception switch
        {
            ValidationException validationEx => (HttpStatusCode.BadRequest, CreateErrorResponse(validationEx)),
            NotFoundException notFoundEx => (HttpStatusCode.NotFound, CreateErrorResponse(notFoundEx)),
            UnauthorizedException unauthorizedEx => (HttpStatusCode.Unauthorized, CreateErrorResponse(unauthorizedEx)),
            ConflictException conflictEx => (HttpStatusCode.Conflict, CreateErrorResponse(conflictEx)),
            ApplicationException appEx => (HttpStatusCode.BadRequest, CreateErrorResponse(appEx)),
            _ => (HttpStatusCode.InternalServerError, CreateGenericErrorResponse(exception))
        };

        if (response != null)
        {
            response.StatusCode = statusCode;
            response.Headers.Add("Content-Type", "application/json");
            await response.WriteStringAsync(JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            }));
        }
    }

    private static object CreateErrorResponse(ApplicationException exception)
    {
        return new
        {
            error = new
            {
                code = exception.ErrorCode,
                message = exception.Message,
                details = exception.Details.Count > 0 ? exception.Details : null,
                timestamp = DateTime.UtcNow
            }
        };
    }

    private static object CreateGenericErrorResponse(Exception exception)
    {
        return new
        {
            error = new
            {
                code = "INTERNAL_SERVER_ERROR",
                message = "Ha ocurrido un error interno del servidor.",
                timestamp = DateTime.UtcNow
            }
        };
    }
}