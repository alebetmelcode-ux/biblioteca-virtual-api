using MediatR;
using Application.Common.DTOs;

namespace Application.Features.Roles.Queries;

public sealed record GetAllRolesIncludeInactivosQuery : IRequest<List<RolDto>>;