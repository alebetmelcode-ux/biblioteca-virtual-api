using Application.Common.DTOs;
using MediatR;

namespace Application.Features.Categorias.Queries;

public sealed record GetAllCategoriasIncludeInactivosQuery : IRequest<List<CategoriaDto>>;