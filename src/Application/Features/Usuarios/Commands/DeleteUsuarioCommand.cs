using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Features.Usuarios.Commands;

// ── Command ──────────────────────────────────────────────────────────────────
public sealed record DeleteUsuarioCommand(int Id) : IRequest<Unit>;
