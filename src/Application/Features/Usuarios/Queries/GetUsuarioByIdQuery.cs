using Application.Common.DTOs;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Usuarios.Queries;

// ── Query ────────────────────────────────────────────────────────────────────
public sealed record GetUsuarioByIdQuery(int Id) : IRequest<UsuarioDto>;
