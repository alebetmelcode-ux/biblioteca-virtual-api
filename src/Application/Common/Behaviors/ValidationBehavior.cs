using FluentValidation;
using MediatR;

namespace Application.Common.Behaviors;

/// <summary>
/// Pipeline behavior de MediatR que ejecuta los validadores de FluentValidation
/// antes de que el request llegue al Handler.
/// Si hay errores de validación lanza ValidationException (HTTP 400 en la API).
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        => _validators = validators;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var errores = _validators
            .Select(v => v.Validate(context))
            .Where(r => !r.IsValid)
            .SelectMany(r => r.Errors)
            .ToList();

        if (errores.Count > 0)
            throw new ValidationException(errores);

        return await next();
    }
}