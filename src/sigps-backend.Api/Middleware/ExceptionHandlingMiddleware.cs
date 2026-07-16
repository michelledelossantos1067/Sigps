using System.Net;
using System.Text.Json;
using Domain.Exceptions;
using FluentValidation;

namespace Api.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, response) = MapException(exception, context);

        // Solo se loguean como error los 500; el resto son errores esperables del cliente.
        if (statusCode == (int)HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "Excepción no controlada. TraceId: {TraceId}", context.TraceIdentifier);
        }
        else
        {
            _logger.LogWarning(exception, "Excepción manejada ({Code}). TraceId: {TraceId}",
                response.Code, context.TraceIdentifier);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
    }

    private static (int StatusCode, ApiErrorResponse Response) MapException(Exception exception, HttpContext context)
    {
        var traceId = context.TraceIdentifier;

        return exception switch
        {
            NotFoundException notFound => (
                (int)HttpStatusCode.NotFound,
                new ApiErrorResponse
                {
                    Code = notFound.Code,
                    Message = notFound.Message,
                    TraceId = traceId
                }),

            ConflictException conflict => (
                (int)HttpStatusCode.Conflict,
                new ApiErrorResponse
                {
                    Code = conflict.Code,
                    Message = conflict.Message,
                    TraceId = traceId
                }),

            DomainValidationException domainValidation => (
                (int)HttpStatusCode.BadRequest,
                new ApiErrorResponse
                {
                    Code = domainValidation.Code,
                    Message = domainValidation.Message,
                    Details = domainValidation.Errors,
                    TraceId = traceId
                }),
            FluentValidation.ValidationException fluentValidation => (
                (int)HttpStatusCode.BadRequest,
                new ApiErrorResponse
                {
                    Code = "VALIDATION_ERROR",
                    Message = "Se encontraron uno o más errores de validación.",
                    Details = fluentValidation.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).ToArray()),
                    TraceId = traceId
                }),

            _ => (
                (int)HttpStatusCode.InternalServerError,
                new ApiErrorResponse
                {
                    Code = "INTERNAL_SERVER_ERROR",
                    Message = "Ocurrió un error inesperado. Contacte al administrador si el problema persiste.",
                    TraceId = traceId
                })
        };
    }
}