using Application.Common.DTOs;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Categorias.Queries;

public sealed record GetAllCategoriasQuery : IRequest<List<CategoriaDto>>;