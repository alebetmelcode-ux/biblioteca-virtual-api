using MediatR;

namespace Application.Features.Categorias.Commands;

public sealed record ActivarCategoriaCommand(int Id) : IRequest;