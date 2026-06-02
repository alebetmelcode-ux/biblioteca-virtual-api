using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Documentos.Commands;

// ── Validator ─────────────────────────────────────────────────────────────────
public sealed class CreateDocumentoCommandValidator : AbstractValidator<CreateDocumentoCommand>
{
    public CreateDocumentoCommandValidator()
    {
        RuleFor(x => x.Titulo)
            .NotEmpty().WithMessage("El título es obligatorio.")
            .MaximumLength(200).WithMessage("El título no puede superar los 200 caracteres.");

        RuleFor(x => x.Autor)
            .MaximumLength(150).WithMessage("El autor no puede superar los 150 caracteres.")
            .When(x => x.Autor is not null);

        RuleFor(x => x.RutaArchivo)
            .NotEmpty().WithMessage("La ruta del archivo es obligatoria.")
            .MaximumLength(500).WithMessage("La ruta no puede superar los 500 caracteres.");

        RuleFor(x => x.IdCategoria)
            .GreaterThan(0).WithMessage("La categoría es obligatoria.");

        RuleFor(x => x.IdUsuario)
            .GreaterThan(0).WithMessage("El usuario es obligatorio.");
    }
}
