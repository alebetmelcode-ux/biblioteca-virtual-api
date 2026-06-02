using FluentValidation;

namespace Application.Features.Documentos.Commands;

public sealed class ActivarDocumentoCommandValidator : AbstractValidator<ActivarDocumentoCommand>
{
    public ActivarDocumentoCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El Id del documento no es válido.");
    }
}