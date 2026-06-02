using Application.Common.DTOs;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Usuarios.Queries;

// ── Query ────────────────────────────────────────────────────────────────────
public sealed record GetAllUsuariosQuery : IRequest<List<UsuarioDto>>;

