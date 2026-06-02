using MediatR;
using Application.Common.DTOs;

namespace Application.Features.Usuarios.Queries;

public sealed record GetAllUsuariosIncludeInactivosQuery : IRequest<List<UsuarioDto>>;