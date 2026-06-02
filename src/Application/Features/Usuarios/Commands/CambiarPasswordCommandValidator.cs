using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Usuarios.Commands;

// ── Validator ─────────────────────────────────────────────────────────────────
public sealed class CambiarPasswordCommandValidator : AbstractValidator<CambiarPasswordCommand>
{
    public CambiarPasswordCommandValidator()
    {
        RuleFor(x => x.IdUsuario).GreaterThan(0).WithMessage("El Id del usuario no es válido.");

        RuleFor(x => x.PasswordActual)
            .NotEmpty().WithMessage("El password actual es obligatorio.");

        RuleFor(x => x.NuevoPassword)
            .NotEmpty().WithMessage("El nuevo password es obligatorio.")
            .MinimumLength(8).WithMessage("El password debe tener al menos 8 caracteres.")
            .MaximumLength(100).WithMessage("El password no puede superar los 100 caracteres.")
            .NotEqual(x => x.PasswordActual).WithMessage("El nuevo password debe ser diferente al actual.");
    }
}

