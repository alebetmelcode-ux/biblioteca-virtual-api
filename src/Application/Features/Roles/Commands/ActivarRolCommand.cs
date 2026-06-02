using MediatR;

namespace Application.Features.Roles.Commands;

public sealed record ActivarRolCommand(int Id) : IRequest;