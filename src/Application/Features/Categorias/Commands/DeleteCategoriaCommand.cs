using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Features.Categorias.Commands;

public sealed record DeleteCategoriaCommand(int Id) : IRequest<Unit>;