using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Usuarios.Commands;

// ── Command ──────────────────────────────────────────────────────────────────
public sealed record UpdateUsuarioCommand(int Id, string Nombre, string Email) : IRequest<Unit>;

