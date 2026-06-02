using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Usuarios.Commands;


// ── Validator ─────────────────────────────────────────────────────────────────
public sealed class RevocarRolCommandValidator : AbstractValidator<RevocarRolCommand>
{
    public RevocarRolCommandValidator()
    {
        RuleFor(x => x.IdUsuario).GreaterThan(0).WithMessage("El Id del usuario no es válido.");
        RuleFor(x => x.IdRol).GreaterThan(0).WithMessage("El Id del rol no es válido.");
    }
}
