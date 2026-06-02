using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Features.Roles.Commands;

public sealed record UpdateRolCommand(int Id, string Nombre) : IRequest<Unit>;
