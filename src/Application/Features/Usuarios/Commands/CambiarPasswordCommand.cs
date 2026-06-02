using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Usuarios.Commands;

// ── Command ──────────────────────────────────────────────────────────────────
public sealed record CambiarPasswordCommand(int IdUsuario, string PasswordActual, string NuevoPassword) : IRequest<Unit>;

