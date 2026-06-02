using Application.Common.DTOs;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Categorias.Queries;

public sealed record GetCategoriaByIdQuery(int Id) : IRequest<CategoriaDto>;