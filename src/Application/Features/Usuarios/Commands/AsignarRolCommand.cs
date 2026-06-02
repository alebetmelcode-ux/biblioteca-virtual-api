using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Usuarios.Commands;

// ── Command ──────────────────────────────────────────────────────────────────
public sealed record AsignarRolCommand(int IdUsuario, int IdRol) : IRequest<Unit>;
