using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Documentos.Commands;


// ── Validator ─────────────────────────────────────────────────────────────────
public sealed class UpdateDocumentoCommandValidator : AbstractValidator<UpdateDocumentoCommand>
{
    public UpdateDocumentoCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El Id del documento no es válido.");

        RuleFor(x => x.Titulo)
            .NotEmpty().WithMessage("El título es obligatorio.")
            .MaximumLength(200).WithMessage("El título no puede superar los 200 caracteres.");

        RuleFor(x => x.Autor)
            .MaximumLength(150).WithMessage("El autor no puede superar los 150 caracteres.")
            .When(x => x.Autor is not null);

        RuleFor(x => x.IdCategoria)
            .GreaterThan(0).WithMessage("La categoría es obligatoria.");
    }
}
