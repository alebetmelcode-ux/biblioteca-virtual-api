using MediatR;

namespace Application.Features.Usuarios.Commands;

public sealed record ActivarUsuarioCommand(int Id) : IRequest;