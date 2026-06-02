using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Usuarios.Commands;

// ── Command ──────────────────────────────────────────────────────────────────
public sealed record CreateUsuarioCommand(
    string Nombre,
    string Email,
    string Password,       // texto plano — se hashea en el Handler
    List<int> RolesIds        // al menos un rol obligatorio
) : IRequest<int>;

