using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Usuarios.Commands;



// ── Validator ─────────────────────────────────────────────────────────────────
public sealed class CreateUsuarioCommandValidator : AbstractValidator<CreateUsuarioCommand>
{
    public CreateUsuarioCommandValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(120).WithMessage("El nombre no puede superar los 120 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es obligatorio.")
            .MaximumLength(120).WithMessage("El email no puede superar los 120 caracteres.")
            .EmailAddress().WithMessage("El formato del email no es válido.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("El password es obligatorio.")
            .MinimumLength(8).WithMessage("El password debe tener al menos 8 caracteres.")
            .MaximumLength(100).WithMessage("El password no puede superar los 100 caracteres.");

        RuleFor(x => x.RolesIds)
            .NotEmpty().WithMessage("El usuario debe tener al menos un rol asignado.")
            .ForEach(r => r.GreaterThan(0).WithMessage("Id de rol no válido."));
    }
}

