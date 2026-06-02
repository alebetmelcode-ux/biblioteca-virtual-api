using Application.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace API.Middleware;

/// <summary>
/// Manejador global de excepciones (.NET 9 IExceptionHandler).
/// Convierte excepciones de dominio/aplicación en respuestas HTTP estandarizadas
/// usando ProblemDetails (RFC 9457). El frontend Angular lee estos campos
/// para mostrar errores en Toast o mapearlos a controles del formulario.
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        => _logger = logger;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken ct)
    {
        _logger.LogError(exception, "Excepción no controlada: {Mensaje}", exception.Message);

        context.Response.ContentType = "application/problem+json";

        switch (exception)
        {
            // 404 — entidad no encontrada (lanzada por handlers)
            case NotFoundException notFound:
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = 404,
                    Title = "Recurso no encontrado",
                    Detail = notFound.Message
                }, ct);
                break;

            // 400 — errores de validación de FluentValidation
            // El frontend mapea 'errors' a los controles del FormGroup<T>
            // mediante .setErrors({ serverError: mensaje })
            case ValidationException ve:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                var erroresCampos = ve.Errors
                    .GroupBy(e => e.PropertyName, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );
                await context.Response.WriteAsJsonAsync(new ValidationProblemDetails(erroresCampos)
                {
                    Status = 400,
                    Title = "Error de validación"
                }, ct);
                break;

            // 400 — reglas de negocio violadas en constructores fuertes del Dominio
            case ArgumentException argEx:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = 400,
                    Title = "Solicitud inválida",
                    Detail = argEx.Message
                }, ct);
                break;

            // 401 — usuario no autenticado
            case UnauthorizedAccessException:
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = 401,
                    Title = "No autorizado",
                    Detail = "Debe iniciar sesión para realizar esta acción."
                }, ct);
                break;

            // 500 — cualquier otra excepción inesperada
            default:
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = 500,
                    Title = "Error interno del servidor",
                    Detail = "Ocurrió un error inesperado. Contacte al administrador."
                }, ct);
                break;
        }

        return true; // excepción manejada, no continúa el pipeline
    }
}